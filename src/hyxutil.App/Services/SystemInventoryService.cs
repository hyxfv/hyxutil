using System.Management;
using Microsoft.Win32;
using hyxutil.Core;

namespace hyxutil.Services;

public sealed class SystemInventoryService : ISystemInventory
{
    public Task<SystemInventory> CollectReadOnlyAsync(CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            string edition = ReadRegString(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion", "ProductName") ?? "Windows";
            string displayVer = ReadRegString(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion", "DisplayVersion") ?? "";
            string build = ReadRegString(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion", "CurrentBuild") ?? "";
            string winVer = $"{displayVer} (Build {build})".Trim();

            string cpu = QueryWmiFirst("SELECT Name FROM Win32_Processor", "Name") ?? "Unknown CPU";
            string gpu = QueryWmiFirst("SELECT Name FROM Win32_VideoController", "Name") ?? "Standard Display Adapter";
            string vendor = DetectGpuVendor(gpu);
            string boardMfg = QueryWmiFirst("SELECT Manufacturer FROM Win32_BaseBoard", "Manufacturer") ?? "";
            string boardProd = QueryWmiFirst("SELECT Product FROM Win32_BaseBoard", "Product") ?? "Unknown Motherboard";
            string bios = QueryWmiFirst("SELECT SMBIOSBIOSVersion FROM Win32_BIOS", "SMBIOSBIOSVersion") ?? "Unknown BIOS";

            bool virtEnabled = false;
            try
            {
                using var s = new ManagementObjectSearcher("SELECT VirtualizationFirmwareEnabled FROM Win32_Processor");
                foreach (ManagementObject o in s.Get())
                    if (o["VirtualizationFirmwareEnabled"] is bool b) virtEnabled = b;
            }
            catch { }

            long totalMem = 0;
            try
            {
                using var s = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
                foreach (ManagementObject o in s.Get())
                    totalMem = Convert.ToInt64(o["TotalPhysicalMemory"]);
            }
            catch { }

            return new SystemInventory(
                WindowsEdition: edition,
                WindowsVersion: winVer,
                Architecture: Environment.Is64BitOperatingSystem ? "x64" : "x86",
                Processor: cpu.Trim(),
                CoreCount: Math.Max(1, Environment.ProcessorCount / 2),
                ThreadCount: Environment.ProcessorCount,
                GpuName: gpu.Trim(),
                GpuVendor: vendor,
                Motherboard: $"{boardMfg} {boardProd}".Trim(),
                BiosVersion: bios.Trim(),
                VirtualizationFirmwareEnabled: virtEnabled,
                InstalledMemoryBytes: totalMem,
                CollectedAt: DateTimeOffset.Now
            );
        }, cancellationToken);
    }

    private static string DetectGpuVendor(string gpuName)
    {
        if (gpuName.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase) || gpuName.Contains("GeForce", StringComparison.OrdinalIgnoreCase))
            return "NVIDIA";
        if (gpuName.Contains("AMD", StringComparison.OrdinalIgnoreCase) || gpuName.Contains("Radeon", StringComparison.OrdinalIgnoreCase))
            return "AMD";
        if (gpuName.Contains("Intel", StringComparison.OrdinalIgnoreCase) || gpuName.Contains("Arc", StringComparison.OrdinalIgnoreCase))
            return "Intel";
        return "General";
    }

    private static string? ReadRegString(string subKey, string name)
    {
        using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
        using var key = baseKey.OpenSubKey(subKey, false);
        return key?.GetValue(name)?.ToString();
    }

    private static string? QueryWmiFirst(string query, string property)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            foreach (ManagementObject obj in searcher.Get())
            {
                var val = obj[property]?.ToString();
                if (!string.IsNullOrWhiteSpace(val)) return val;
            }
        }
        catch { }
        return null;
    }
}
