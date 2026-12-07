using System.Diagnostics;
using System.Net.NetworkInformation;

namespace hyxutil.Services;

public sealed record NetworkAdapterSummary(string Name, string Description, string Status, long SpeedMbps);

public sealed class NetworkAdvisorService
{
    public List<NetworkAdapterSummary> GetActiveAdapters()
    {
        return NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up &&
                        n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .Select(n => new NetworkAdapterSummary(
                n.Name,
                n.Description,
                n.OperationalStatus.ToString(),
                n.Speed / 1_000_000))
            .ToList();
    }

    public (bool Success, string Message) ApplyDnsPreset(string interfaceName, string preset)
    {
        if (!TweakOperationService.IsRunningAsAdministrator())
            return (false, "Changing DNS servers requires Administrator privileges.");

        var (primary, secondary) = preset switch
        {
            "Cloudflare" => ("1.1.1.1", "1.0.0.1"),
            "Google" => ("8.8.8.8", "8.8.4.4"),
            "Quad9" => ("9.9.9.9", "149.112.112.112"),
            _ => ("DHCP", "")
        };

        try
        {
            if (primary == "DHCP")
            {
                RunNetsh($"interface ipv4 set dns name=\"{interfaceName}\" source=dhcp");
                return (true, $"Reset DNS on '{interfaceName}' to Automatic (DHCP).");
            }

            RunNetsh($"interface ipv4 set dns name=\"{interfaceName}\" static {primary} primary");
            RunNetsh($"interface ipv4 add dns name=\"{interfaceName}\" {secondary} index=2");
            return (true, $"Set {preset} DNS ({primary} / {secondary}) on '{interfaceName}'.");
        }
        catch (Exception ex) { return (false, $"DNS update failed: {ex.Message}"); }
    }

    public (bool Success, string Message) FlushAndResetStack()
    {
        try
        {
            RunCommand("ipconfig.exe", "/flushdns");
            if (TweakOperationService.IsRunningAsAdministrator())
            {
                RunNetsh("int ip reset");
                RunNetsh("winsock reset");
            }
            return (true, "DNS cache flushed and network stack refreshed.");
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    private static void RunNetsh(string args) => RunCommand("netsh.exe", args);

    private static void RunCommand(string file, string args)
    {
        using var p = Process.Start(new ProcessStartInfo
        {
            FileName = file,
            Arguments = args,
            CreateNoWindow = true,
            UseShellExecute = false
        });
        p?.WaitForExit(6000);
    }
}
