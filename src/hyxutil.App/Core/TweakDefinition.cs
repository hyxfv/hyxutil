namespace hyxutil.Core;

public enum TweakCategory
{
    General,
    Hardware,
    Debloater,
    Network,
    Advanced
}

public enum TweakActionKind
{
    RegistryDword,
    RegistryString,
    ServiceStartup,
    CustomHandler
}

public sealed record TweakDefinition(
    string Id,
    string Name,
    TweakCategory Category,
    string SubGroup,
    bool IsRecommended,
    bool HasFullUndo,
    string ShortDescription,
    string DetailedExplanation,
    string Benefit,
    string TradeOff,
    bool RequiresAdministrator,
    bool RequiresReboot,
    TweakActionKind ActionKind,
    string TargetPath,
    string TargetName,
    object ApplyValue,
    object DefaultRestoreValue,
    string FixTitle,
    string FixDescription
);
