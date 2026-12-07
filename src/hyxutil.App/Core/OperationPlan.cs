namespace hyxutil.Core;

public sealed record OperationPlan(
    string Id,
    string Summary,
    IReadOnlyList<string> PreflightChecks,
    IReadOnlyList<string> PlannedActions,
    IReadOnlyList<string> Warnings,
    bool RequiresAdministrator,
    bool RequiresReboot);

public sealed record OperationResult(
    bool Success,
    string Message,
    bool IsEnabled,
    DateTimeOffset CompletedAt,
    string? LogPath = null);
