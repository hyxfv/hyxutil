namespace hyxutil.Models;

public sealed record TweakStateDto(
    string Id,
    string Name,
    string Category,
    string SubGroup,
    bool IsRecommended,
    bool HasFullUndo,
    bool IsEnabled,
    bool HasBackup,
    bool RequiresReboot,
    string ShortDescription,
    string DetailedExplanation,
    string Benefit,
    string TradeOff,
    string FixTitle,
    string FixDescription
);

public sealed record CleanupCandidate(
    string Id,
    string Name,
    string Path,
    string Category,
    long SizeBytes,
    string Reason,
    bool IsSelected
)
{
    public string FormattedSize => SizeBytes switch
    {
        >= 1_073_741_824 => $"{SizeBytes / 1_073_741_824.0:F2} GB",
        >= 1_048_576 => $"{SizeBytes / 1_048_576.0:F1} MB",
        >= 1024 => $"{SizeBytes / 1024.0:F0} KB",
        _ => $"{SizeBytes} B"
    };
}

public sealed record ServiceEntryItem(
    string ServiceName,
    string DisplayName,
    string CurrentStartMode,
    string Status,
    string RecommendedMode,
    string Notes
);

public sealed record AppxPackageItem(
    string Name,
    string PackageFullName,
    string Publisher,
    bool IsRecommendedToRemove
);

public sealed record StartupAppItem(
    string Name,
    string Command,
    string Location,
    bool IsEnabled
);
