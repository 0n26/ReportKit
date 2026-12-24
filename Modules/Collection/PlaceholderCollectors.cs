using ReportKit.Core;

namespace ReportKit.Modules.Collection;

/// <summary>
/// Stage 0 placeholders: they define the report contents shown in the
/// confirmation preview, but collect nothing yet. Stage 1 replaces
/// each with a real collector behind the same contract.
/// </summary>
internal sealed class LogTailCollector : IReportDataCollector
{
    public string SectionName => "log";
    public string PreviewLine =>
        "Last ~500 lines of BepInEx/LogOutput.log (private data scrubbed)";
    public void Collect(ReportDraft draft) { /* stage 1 */ }
}

internal sealed class VersionsCollector : IReportDataCollector
{
    public string SectionName => "versions";
    public string PreviewLine => "Game, BepInEx and mod versions";
    public void Collect(ReportDraft draft) { /* stage 1 */ }
}

internal sealed class PluginListCollector : IReportDataCollector
{
    public string SectionName => "plugins";
    public string PreviewLine => "List of installed plugins";
    public void Collect(ReportDraft draft) { /* stage 1 */ }
}
