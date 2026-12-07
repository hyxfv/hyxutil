using System.Diagnostics;
using System.IO;
using System.Management;
using System.Security.Principal;
using System.ServiceProcess;
using Microsoft.Win32;
using hyxutil.Core;

namespace hyxutil.Services;

public sealed class TweakOperationService : IOperationExecutor
{
    private readonly TweakCatalog _catalog;
    private readonly BackupAndRestoreService _backup;

    public TweakOperationService(TweakCatalog catalog, BackupAndRestoreService backup)
    {
        _catalog = catalog;
        _backup = backup;
    }

    public static bool IsRunningAsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    public bool IsTweakApplied(TweakDefinition def)
    {
        try
        {
            if (def.Id == "adv-svchost-split")
            {
                object? val = ReadRegistryValue(def.TargetPath, def.TargetName);
                return val is int i && i > 4_000_000;
            }

            if (def.ActionKind == TweakActionKind.RegistryString)
            {
                object? val = ReadRegistryValue(def.TargetPath, def.TargetName);
                return string.Equals(val?.ToString(), def.ApplyValue.ToString(), StringComparison.OrdinalIgnoreCase);
            }

            string regPath = def.ActionKind == TweakActionKind.ServiceStartup
                ? $@"HKLM\SYSTEM\CurrentControlSet\Services\{def.TargetPath}"
                : def.TargetPath;

            object? dwordVal = ReadRegistryValue(regPath, def.TargetName);
            return dwordVal is int d && d == Convert.ToInt32(def.ApplyValue);
        }
        catch { return false; }
    }

    public Task<OperationPlan> CreatePlanAsync(string operationId, CancellationToken cancellationToken = default)
    {
        var def = _catalog.Items.First(x => x.Id == operationId);
        return Task.FromResult(new OperationPlan(
            Id: def.Id,
            Summary: def.Name,
            PreflightChecks: [def.RequiresAdministrator ? "Requires Administrator privileges" : "User-level HKCU operation"],
            PlannedActions: [$"{def.ActionKind}: {def.TargetPath}\\{def.TargetName} -> {def.ApplyValue}"],
            Warnings: [def.TradeOff],
            RequiresAdministrator: def.RequiresAdministrator,
            RequiresReboot: def.RequiresReboot
        ));
    }

    public Task<OperationResult> ExecuteAsync(OperationPlan plan, bool userConfirmed, CancellationToken cancellationToken = default)
    {
        if (!userConfirmed)
            return Task.FromResult(new OperationResult(false, "Cancelled.", false, DateTimeOffset.Now));

        var def = _catalog.Items.FirstOrDefault(x => x.Id == plan.Id);
        if (def is null)
            return Task.FromResult(new OperationResult(false, $"Unknown tweak '{plan.Id}'.", false, DateTimeOffset.Now));

        return Task.Run(() =>
        {
            try
            {
                if (def.RequiresAdministrator && !IsRunningAsAdministrator())
                    return new OperationResult(false, $"'{def.Name}' requires Administrator privileges.", IsTweakApplied(def), DateTimeOffset.Now);

                string regPath = def.ActionKind == TweakActionKind.ServiceStartup
                    ? $@"HKLM\SYSTEM\CurrentControlSet\Services\{def.TargetPath}"
                    : def.TargetPath;

                object? prev = ReadRegistryValue(regPath, def.TargetName);
                _backup.CaptureBaseline(new TweakBackupRecord(
                    def.Id, def.Name, regPath, def.TargetName, prev, prev is not null, DateTimeOffset.Now));

                if (def.Id == "hw-hyx-powerplan")
                {
                    string powPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TweaksData", "hyx.pow");
                    if (File.Exists(powPath))
                    {
                        var outTxt = RunHiddenProcess("powercfg.exe", $"/import \"{powPath}\"");
                        var guid = ExtractGuid(outTxt);
                        if (!string.IsNullOrEmpty(guid))
                            RunHiddenProcess("powercfg.exe", $"/setactive {guid}");
                    }
                    WriteRegistryDword(def.TargetPath, def.TargetName, 1);
                    return new OperationResult(true, "Applied custom power plan.", true, DateTimeOffset.Now);
                }

                if (def.Id == "hw-hyx-nvidia-nip")
                {
                    string nipPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TweaksData", "hyx.nip");
                    string toolsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools");
                    string? inspectorExe = Directory.Exists(toolsDir)
                        ? Directory.GetFiles(toolsDir, "*Inspector*.exe", SearchOption.TopDirectoryOnly).FirstOrDefault()
                        : null;

                    if (File.Exists(nipPath) && inspectorExe is not null)
                    {
                        RunHiddenProcess(inspectorExe, $"\"{nipPath}\" -silent");
                        WriteRegistryDword(def.TargetPath, def.TargetName, 1);
                        return new OperationResult(true, "Applied custom NVIDIA profile.", true, DateTimeOffset.Now);
                    }
                    else if (File.Exists(nipPath))
                    {
                        Process.Start(new ProcessStartInfo(nipPath) { UseShellExecute = true });
                        WriteRegistryDword(def.TargetPath, def.TargetName, 1);
                        return new OperationResult(true, "Opened custom NVIDIA profile.", true, DateTimeOffset.Now);
                    }
                }

                if (def.Id == "gen-hibernation")
                    RunHiddenProcess("powercfg.exe", "/hibernate off");

                if (def.Id == "adv-svchost-split")
                {
                    int memKb = GetPhysicalMemoryKb();
                    WriteRegistryDword(def.TargetPath, def.TargetName, memKb);
                }
                else if (def.Id == "deb-onedrive")
                {
                    WriteRegistryDword(def.TargetPath, def.TargetName, 1);
                    UninstallOneDriveSilent();
                }
                else if (def.Id == "hw-gpu-msi")
                {
                    EnablePciGpuMsiMode();
                    WriteRegistryDword(def.TargetPath, def.TargetName, 1);
                }
                else if (def.Id == "deb-svc-bundle")
                {
                    ApplyServiceBundle();
                }
                else if (def.Id == "deb-svc-xbox-all")
                {
                    foreach (var s in new[] { "XblAuthManager", "XblGameSave", "XboxGipSvc", "XboxNetApiSvc" })
                    {
                        TryStopService(s);
                        WriteRegistryDword($@"HKLM\SYSTEM\CurrentControlSet\Services\{s}", "Start", 4);
                    }
                }
                else if (def.Id == "net-teredo-disable")
                {
                    RunHiddenProcess("netsh.exe", "interface teredo set state disabled");
                    WriteRegistryDword(def.TargetPath, def.TargetName, 1);
                }
                else if (def.Id == "net-tcp-autotuning")
                {
                    RunHiddenProcess("netsh.exe", "int tcp set global autotuninglevel=normal");
                    WriteRegistryDword(def.TargetPath, def.TargetName, 1);
                }
                else if (def.Id == "net-ecn-disable")
                {
                    RunHiddenProcess("netsh.exe", "int tcp set global ecncapability=disabled");
                    WriteRegistryDword(def.TargetPath, def.TargetName, 1);
                }
                else if (def.ActionKind == TweakActionKind.ServiceStartup)
                {
                    TryStopService(def.TargetPath);
                    WriteRegistryDword(regPath, "Start", Convert.ToInt32(def.ApplyValue));
                }
                else if (def.ActionKind == TweakActionKind.RegistryString)
                {
                    WriteRegistryString(def.TargetPath, def.TargetName, def.ApplyValue.ToString() ?? "");
                }
                else
                {
                    WriteRegistryDword(def.TargetPath, def.TargetName, Convert.ToInt32(def.ApplyValue));
                }

                ApplyCompanionKeys(def.Id);

                bool nowEnabled = IsTweakApplied(def);
                string rebootNote = def.RequiresReboot ? " (Reboot recommended)" : "";
                return new OperationResult(true, $"Enabled: {def.Name}{rebootNote}", nowEnabled, DateTimeOffset.Now);
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"Failed '{def.Name}': {ex.Message}", IsTweakApplied(def), DateTimeOffset.Now);
            }
        }, cancellationToken);
    }

    public Task<OperationResult> RevertAsync(string operationId, CancellationToken cancellationToken = default)
    {
        var def = _catalog.Items.FirstOrDefault(x => x.Id == operationId);
        if (def is null)
            return Task.FromResult(new OperationResult(false, $"Unknown tweak '{operationId}'.", false, DateTimeOffset.Now));

        return Task.Run(() =>
        {
            try
            {
                if (def.RequiresAdministrator && !IsRunningAsAdministrator())
                    return new OperationResult(false, $"Reverting '{def.Name}' requires Administrator privileges.", IsTweakApplied(def), DateTimeOffset.Now);

                if (def.Id == "hw-hyx-powerplan")
                {
                    RunHiddenProcess("powercfg.exe", "/setactive 381b4222-f694-41f0-9685-ff5bb260df2e");
                }

                if (def.Id == "gen-hibernation")
                    RunHiddenProcess("powercfg.exe", "/hibernate on");

                if (def.Id == "deb-onedrive")
                {
                    DeleteRegistryValue(def.TargetPath, def.TargetName);
                    ReinstallOneDrive();
                }

                if (def.Id == "deb-svc-bundle")
                {
                    WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\CscService", "Start", 3);
                    WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\DiagTrack", "Start", 2);
                    TryStartService("DiagTrack");
                    WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\MapsBroker", "Start", 2);
                    WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\StorSvc", "Start", 2);
                    WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\SharedAccess", "Start", 3);
                }

                if (def.Id == "deb-svc-xbox-all")
                {
                    foreach (var s in new[] { "XblAuthManager", "XblGameSave", "XboxGipSvc", "XboxNetApiSvc" })
                        WriteRegistryDword($@"HKLM\SYSTEM\CurrentControlSet\Services\{s}", "Start", 3);
                }

                if (def.Id == "net-teredo-disable")
                    RunHiddenProcess("netsh.exe", "interface teredo set state default");

                string regPath = def.ActionKind == TweakActionKind.ServiceStartup
                    ? $@"HKLM\SYSTEM\CurrentControlSet\Services\{def.TargetPath}"
                    : def.TargetPath;

                var snap = _backup.ConsumeBackup(def.Id);

                if (snap is not null && !snap.ExistedBefore)
                {
                    DeleteRegistryValue(regPath, def.TargetName);
                }
                else if (def.ActionKind == TweakActionKind.RegistryString)
                {
                    WriteRegistryString(regPath, def.TargetName, def.DefaultRestoreValue.ToString() ?? "");
                }
                else
                {
                    WriteRegistryDword(regPath, def.TargetName, Convert.ToInt32(def.DefaultRestoreValue));
                }

                if (def.ActionKind == TweakActionKind.ServiceStartup)
                    TryStartService(def.TargetPath);

                return new OperationResult(true, $"Restored: {def.Name}", false, DateTimeOffset.Now);
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"Failed to restore '{def.Name}': {ex.Message}", IsTweakApplied(def), DateTimeOffset.Now);
            }
        }, cancellationToken);
    }

    public Task<OperationResult> RunSystemFixAsync(string fixTag)
    {
        return Task.Run(() =>
        {
            try
            {
                if (!IsRunningAsAdministrator())
                    return new OperationResult(false, "System Fixes require Administrator privileges.", false, DateTimeOffset.Now);

                switch (fixTag)
                {
                    case "fix-defender":
                        DeleteRegistryValue(@"HKLM\SOFTWARE\Policies\Microsoft\Windows Defender", "DisableAntiSpyware");
                        DeleteRegistryValue(@"HKLM\SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection", "DisableRealtimeMonitoring");
                        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\WinDefend", "Start", 2);
                        TryStartService("WinDefend");
                        return new OperationResult(true, "Windows Defender restored and WinDefend set to Automatic.", false, DateTimeOffset.Now);

                    case "fix-firewall":
                        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\mpssvc", "Start", 2);
                        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\BFE", "Start", 2);
                        TryStartService("BFE");
                        TryStartService("mpssvc");
                        return new OperationResult(true, "Windows Defender Firewall restored.", false, DateTimeOffset.Now);

                    case "fix-wifi":
                        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\WlanSvc", "Start", 2);
                        TryStartService("WlanSvc");
                        return new OperationResult(true, "Wi-Fi (WLAN AutoConfig) service restored.", false, DateTimeOffset.Now);

                    case "fix-bluetooth":
                        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\bthserv", "Start", 3);
                        TryStartService("bthserv");
                        return new OperationResult(true, "Bluetooth Support Service restored.", false, DateTimeOffset.Now);

                    case "fix-windows-update":
                        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\wuauserv", "Start", 3);
                        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\BITS", "Start", 3);
                        DeleteRegistryValue(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU", "NoAutoUpdate");
                        return new OperationResult(true, "Windows Update & BITS services restored.", false, DateTimeOffset.Now);

                    default:
                        return RevertAsync(fixTag).GetAwaiter().GetResult();
                }
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"Fix failed: {ex.Message}", false, DateTimeOffset.Now);
            }
        });
    }

    private static string ExtractGuid(string text)
    {
        var match = System.Text.RegularExpressions.Regex.Match(text, @"[0-9a-fA-F]{8}-([0-9a-fA-F]{4}-){3}[0-9a-fA-F]{12}");
        return match.Success ? match.Value : "";
    }

    private static void ApplyServiceBundle()
    {
        TryStopService("CscService");
        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\CscService", "Start", 4);

        TryStopService("DiagTrack");
        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\DiagTrack", "Start", 4);

        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\MapsBroker", "Start", 3);
        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\StorSvc", "Start", 3);

        TryStopService("SharedAccess");
        WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\SharedAccess", "Start", 4);
    }

    private static void ApplyCompanionKeys(string id)
    {
        switch (id)
        {
            case "nv-disable-preemption":
                WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm", "DisableCudaContextPreemption", 1);
                WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "EnablePreemption", 0);
                WriteRegistryDword(@"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "EnablePreemption", 0);
                break;

            case "nv-powermizer":
                const string cls = @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000";
                WriteRegistryDword(cls, "PowerMizerEnable", 1);
                WriteRegistryDword(cls, "PowerMizerLevel", 1);
                WriteRegistryDword(cls, "PerfLevelSrc", 8738);
                break;

            case "nv-driver-telemetry":
                WriteRegistryDword(@"HKLM\SOFTWARE\NVIDIA Corporation\NvControlPanel2\Client", "OptInOrOutPreference", 0);
                break;

            case "hw-display-postproc":
                const string dpp = @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\DisplayPostProcessing";
                WriteRegistryDword(dpp, "Affinity", 0);
                WriteRegistryString(dpp, "Background Only", "True");
                WriteRegistryDword(dpp, "BackgroundPriority", 24);
                WriteRegistryDword(dpp, "Clock Rate", 10000);
                WriteRegistryDword(dpp, "Priority", 8);
                WriteRegistryString(dpp, "Scheduling Category", "High");
                WriteRegistryString(dpp, "SFIO Priority", "High");
                WriteRegistryString(dpp, "Latency Sensitive", "True");
                break;

            case "hw-power-latency-matrix":
                const string pwr = @"HKLM\SYSTEM\CurrentControlSet\Control\Power";
                WriteRegistryDword(pwr, "ExitLatency", 1);
                WriteRegistryDword(pwr, "Latency", 1);
                WriteRegistryDword(pwr, "MinimumThrottlePercent", 0);
                WriteRegistryDword(pwr, "MaximumThrottlePercent", 0);
                WriteRegistryDword(pwr, "MaximumPerformancePercent", 100);
                WriteRegistryDword(pwr, "InitialUnparkCount", 100);
                WriteRegistryDword(pwr, "DefaultD3TransitionLatencyActivelyUsed", 0);
                break;

            case "adv-kernel-dpc-timers":
                const string krn = @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel";
                WriteRegistryDword(krn, "CoalescingTimerInterval", 0);
                WriteRegistryDword(krn, "InterruptSteeringDisabled", 1);
                break;

            case "adv-disable-uac":
                WriteRegistryDword(@"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", "ConsentPromptBehaviorAdmin", 0);
                break;
        }
    }

    private static int GetPhysicalMemoryKb()
    {
        try
        {
            long totalBytes = 0;
            using var s = new ManagementObjectSearcher("SELECT Capacity FROM Win32_PhysicalMemory");
            foreach (ManagementObject o in s.Get())
                totalBytes += Convert.ToInt64(o["Capacity"]);
            if (totalBytes > 0)
                return (int)Math.Min(int.MaxValue, totalBytes / 1024);
        }
        catch { }
        return 33_554_432;
    }

    private static void EnablePciGpuMsiMode()
    {
        try
        {
            using var s = new ManagementObjectSearcher("SELECT PNPDeviceID FROM Win32_VideoController");
            foreach (ManagementObject o in s.Get())
            {
                string? pnp = o["PNPDeviceID"]?.ToString();
                if (string.IsNullOrWhiteSpace(pnp) || !pnp.StartsWith("PCI\\VEN_", StringComparison.OrdinalIgnoreCase))
                    continue;

                string msiPath = $@"HKLM\SYSTEM\CurrentControlSet\Enum\{pnp}\Device Parameters\Interrupt Management\MessageSignaledInterruptProperties";
                WriteRegistryDword(msiPath, "MSISupported", 1);
            }
        }
        catch { }
    }

    private static void UninstallOneDriveSilent()
    {
        string[] candidates =
        [
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86), "OneDriveSetup.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), @"SysWOW64\OneDriveSetup.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), @"System32\OneDriveSetup.exe")
        ];
        var exe = candidates.FirstOrDefault(File.Exists);
        if (exe is not null)
            RunHiddenProcess(exe, "/uninstall");
    }

    private static void ReinstallOneDrive()
    {
        string[] candidates =
        [
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86), "OneDriveSetup.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), @"SysWOW64\OneDriveSetup.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), @"System32\OneDriveSetup.exe")
        ];
        var exe = candidates.FirstOrDefault(File.Exists);
        if (exe is not null)
            Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });
    }

    private static (RegistryHive Hive, string SubKey) ParsePath(string fullPath)
    {
        int idx = fullPath.IndexOf('\\');
        string root = fullPath[..idx].ToUpperInvariant();
        string sub = fullPath[(idx + 1)..];
        var hive = root switch
        {
            "HKLM" => RegistryHive.LocalMachine,
            "HKCU" => RegistryHive.CurrentUser,
            _ => throw new ArgumentException($"Unsupported hive: {root}")
        };
        return (hive, sub);
    }

    private static object? ReadRegistryValue(string fullPath, string name)
    {
        var (hive, sub) = ParsePath(fullPath);
        using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
        using var key = baseKey.OpenSubKey(sub, false);
        return key?.GetValue(name);
    }

    private static void WriteRegistryDword(string fullPath, string name, int value)
    {
        var (hive, sub) = ParsePath(fullPath);
        using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
        using var key = baseKey.CreateSubKey(sub, true);
        key.SetValue(name, value, RegistryValueKind.DWord);
    }

    private static void WriteRegistryString(string fullPath, string name, string value)
    {
        var (hive, sub) = ParsePath(fullPath);
        using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
        using var key = baseKey.CreateSubKey(sub, true);
        key.SetValue(name, value, RegistryValueKind.String);
    }

    private static void DeleteRegistryValue(string fullPath, string name)
    {
        var (hive, sub) = ParsePath(fullPath);
        using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
        using var key = baseKey.OpenSubKey(sub, true);
        key?.DeleteValue(name, false);
    }

    private static void TryStopService(string name)
    {
        try
        {
            using var sc = new ServiceController(name);
            if (sc.Status != ServiceControllerStatus.Stopped)
            {
                sc.Stop();
                sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(4));
            }
        }
        catch { }
    }

    private static void TryStartService(string name)
    {
        try
        {
            using var sc = new ServiceController(name);
            if (sc.Status == ServiceControllerStatus.Stopped)
            {
                sc.Start();
                sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(4));
            }
        }
        catch { }
    }

    private static string RunHiddenProcess(string file, string args)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo
            {
                FileName = file,
                Arguments = args,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                UseShellExecute = false
            });
            string outStr = p?.StandardOutput.ReadToEnd() ?? "";
            p?.WaitForExit(8000);
            return outStr;
        }
        catch { return ""; }
    }
}
