using System.Collections.Generic;

namespace ReportKit.Core;

/// <summary>
/// A report being assembled. The UI creates the draft (mod +
/// description), collectors attach named sections, the scrubber
/// cleans them, the transport sends the result. Modules only ever
/// see this contract, never each other.
/// </summary>
public sealed class ReportDraft
{
    public ReportDraft(ReportMod mod, string description)
    {
        Mod = mod;
        Description = description ?? "";
    }

    public ReportMod Mod { get; }
    public string Description { get; }

    /// <summary>Named data sections attached by collectors,
    /// e.g. "log", "versions", "plugins".</summary>
    public IDictionary<string, string> Sections { get; } =
        new Dictionary<string, string>();
}
