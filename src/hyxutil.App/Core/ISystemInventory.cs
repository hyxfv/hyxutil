namespace hyxutil.Core;

public sealed record SystemInventory(
    string WindowsEdition,
    string WindowsVersion,
    string Architecture,
    string Processor,
    int CoreCount,
    int ThreadCount,
    string GpuName,
    string GpuVendor,
    string Motherboard,
    string BiosVersion,
    bool VirtualizationFirmwareEnabled,
    long InstalledMemoryBytes,
    DateTimeOffset CollectedAt);

public interface ISystemInventory
{
    Task<SystemInventory> CollectReadOnlyAsync(CancellationToken cancellationToken = default);
}
