using System.Diagnostics;
using System.ServiceProcess;
using Microsoft.Win32;
using hyxutil.Models;

namespace hyxutil.Services;

public sealed class DebloatAndServicesManager
{
    private static readonly (string Name, string Recommended, string Notes)[] CuratedServices =
    [
        ("CscService", "Disabled", "Offline Files. Safe to disable if you don't use Offline Files."),
        ("DiagTrack", "Disabled", "Connected User Experiences and Telemetry. Collects diagnostic data for Microsoft."),
        ("MapsBroker", "Manual", "Downloaded Maps Manager. Safe to leave Manual if you don't use offline maps."),
        ("StorSvc", "Manual", "Storage Service. Handles Storage Sense & storage management. Keep Manual."),
        ("SharedAccess", "Disabled", "Internet Connection Sharing (ICS). Safe to disable if you don't use mobile hotspots."),
        ("Spooler", "Manual", "Print Spooler. Set Manual/Disabled if you don't use a printer."),
        ("WSearch", "Manual", "Windows Search Indexer. Set Manual/Disabled to cut background disk indexing."),
        ("SysMain", "Manual", "Superfetch RAM preloader. Safe to set Manual on fast NVMe SSDs."),
        ("DoSvc", "Manual", "Delivery Optimization peer-to-peer Windows Update uploader."),
        ("XblAuthManager", "Manual", "Xbox Live Auth Manager (needed only for Xbox app/Game Pass)."),
        ("XblGameSave", "Manual", "Xbox Live Game Save sync service."),
        ("Fax", "Disabled", "Legacy Windows Fax service.")
    ];

    public List<ServiceEntryItem> GetCuratedServices()
    {
        var list = new List<ServiceEntryItem>();
        foreach (var item in CuratedServices)
        {
            string startMode = ReadStartMode(item.Name);
            string status = "Unknown";
            try
            {
                using var sc = new ServiceController(item.Name);
                status = sc.Status.ToString();
            }
            catch { status = "Not Installed"; }

            list.Add(new ServiceEntryItem(item.Name, item.Name, startMode, status, item.Recommended, item.Notes));
        }
        return list;
    }

    public (bool Success, string Message) SetServiceStartMode(string serviceName, string mode)
    {
        if (!TweakOperationService.IsRunningAsAdministrator())
            return (false, "Changing Windows Service startup modes requires Administrator privileges.");

        int regStart = mode switch
        {
            "Automatic" => 2,
            "Manual" => 3,
            "Disabled" => 4,
            _ => 3
        };

        try
        {
            using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var key = baseKey.OpenSubKey($@"SYSTEM\CurrentControlSet\Services\{serviceName}", true);
            if (key is null)
                return (false, $"Service '{serviceName}' was not found on this Windows edition.");

            key.SetValue("Start", regStart, RegistryValueKind.DWord);
            return (true, $"Set '{serviceName}' startup type to {mode}.");
        }
        catch (Exception ex) { return (false, $"Failed to update '{serviceName}': {ex.Message}"); }
    }

    public List<StartupAppItem> GetStartupApps()
    {
        var items = new List<StartupAppItem>();
        void ReadRunKey(RegistryHive hive, string path, string label)
        {
            try
            {
                using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
                using var key = baseKey.OpenSubKey(path, false);
                if (key is null) return;
                foreach (var valName in key.GetValueNames())
                {
                    string cmd = key.GetValue(valName)?.ToString() ?? "";
                    if (!string.IsNullOrWhiteSpace(valName))
                        items.Add(new StartupAppItem(valName, cmd, label, true));
                }
            }
            catch { }
        }

        ReadRunKey(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run", "HKCU Run");
        ReadRunKey(RegistryHive.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", "HKLM Run");
        return items;
    }

    public (bool Success, string Message) RemoveStartupApp(string name, string location)
    {
        try
        {
            var hive = location.StartsWith("HKLM") ? RegistryHive.LocalMachine : RegistryHive.CurrentUser;
            string path = location.StartsWith("HKLM")
                ? @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run"
                : @"Software\Microsoft\Windows\CurrentVersion\Run";

            using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
            using var key = baseKey.OpenSubKey(path, true);
            key?.DeleteValue(name, false);
            return (true, $"Removed '{name}' from {location} startup.");
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    public Task<List<AppxPackageItem>> GetInstalledAppxPackagesAsync()
    {
        return Task.Run(() =>
        {
            var items = new List<AppxPackageItem>();
            string[] commonBloat =
            [
                "BingNews", "BingWeather", "Clipchamp", "GetHelp", "Getstarted",
                "MicrosoftSolitaireCollection", "People", "SkypeApp", "Todos",
                "WindowsFeedbackHub", "YourPhone", "ZuneMusic", "ZuneVideo", "Copilot"
            ];

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = "-NoProfile -Command \"Get-AppxPackage | Where-Object {$_.NonRemovable -eq $false} | Select-Object Name,PackageFullName,Publisher | ConvertTo-Csv -NoTypeInformation\"",
                    RedirectStandardOutput = true,
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                using var proc = Process.Start(psi);
                string output = proc?.StandardOutput.ReadToEnd() ?? "";
                proc?.WaitForExit(10000);

                foreach (var line in output.Split('\n').Skip(1))
                {
                    var parts = line.Trim().Trim('"').Split("\",\"");
                    if (parts.Length >= 3)
                    {
                        bool isBloat = commonBloat.Any(b => parts[0].Contains(b, StringComparison.OrdinalIgnoreCase));
                        items.Add(new AppxPackageItem(parts[0], parts[1], parts[2], isBloat));
                    }
                }
            }
            catch { }

            return items.OrderByDescending(x => x.IsRecommendedToRemove).ThenBy(x => x.Name).ToList();
        });
    }

    public Task<(bool Success, string Message)> RemoveAppxPackageAsync(string packageFullName)
    {
        return Task.Run(() =>
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -Command \"Remove-AppxPackage -Package '{packageFullName.Replace("'", "''")}'\"",
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                using var proc = Process.Start(psi);
                string err = proc?.StandardError.ReadToEnd() ?? "";
                proc?.WaitForExit(15000);
                return proc?.ExitCode == 0
                    ? (true, $"Removed AppX package: {packageFullName}")
                    : (false, $"Removal failed: {err}");
            }
            catch (Exception ex) { return (false, ex.Message); }
        });
    }

    private static string ReadStartMode(string serviceName)
    {
        try
        {
            using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var key = baseKey.OpenSubKey($@"SYSTEM\CurrentControlSet\Services\{serviceName}", false);
            return key?.GetValue("Start") switch
            {
                2 => "Automatic",
                3 => "Manual",
                4 => "Disabled",
                _ => "Unknown"
            };
        }
        catch { return "Unknown"; }
    }
}
