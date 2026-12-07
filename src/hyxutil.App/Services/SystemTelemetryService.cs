using System.Diagnostics;
using System.Management;

namespace hyxutil.Services;

public sealed record TelemetrySample(
    double CpuPercent,
    double RamPercent,
    double UsedRamGb,
    double TotalRamGb,
    DateTime Timestamp
);

public sealed class SystemTelemetryService : IDisposable
{
    private PerformanceCounter? _cpuCounter;
    private readonly double _totalRamGb;

    public SystemTelemetryService()
    {
        _totalRamGb = DetectTotalRamGb();
        try
        {
            _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total", readOnly: true);
            _ = _cpuCounter.NextValue();
        }
        catch { _cpuCounter = null; }
    }

    public TelemetrySample Sample()
    {
        double cpu = 0;
        try { if (_cpuCounter is not null) cpu = Math.Clamp(Math.Round(_cpuCounter.NextValue(), 1), 0, 100); }
        catch { cpu = 0; }

        var (usedGb, totalGb) = GetMemoryUsageGb();
        double ramPct = totalGb > 0 ? Math.Clamp(Math.Round((usedGb / totalGb) * 100.0, 1), 0, 100) : 0;
        return new TelemetrySample(cpu, ramPct, Math.Round(usedGb, 1), Math.Round(totalGb, 1), DateTime.Now);
    }

    private (double UsedGb, double TotalGb) GetMemoryUsageGb()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem");
            foreach (ManagementObject obj in searcher.Get())
            {
                double totalKb = Convert.ToDouble(obj["TotalVisibleMemorySize"]);
                double freeKb = Convert.ToDouble(obj["FreePhysicalMemory"]);
                return ((totalKb - freeKb) / (1024.0 * 1024.0), totalKb / (1024.0 * 1024.0));
            }
        }
        catch { }
        return (0, _totalRamGb);
    }

    private static double DetectTotalRamGb()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
            foreach (ManagementObject obj in searcher.Get())
                return Convert.ToDouble(obj["TotalPhysicalMemory"]) / 1_073_741_824.0;
        }
        catch { }
        return 16.0;
    }

    public void Dispose() => _cpuCounter?.Dispose();
}
