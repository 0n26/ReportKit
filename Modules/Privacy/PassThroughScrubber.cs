using ReportKit.Core;

namespace ReportKit.Modules.Privacy;

/// <summary>
/// Stage 0 placeholder. Stage 1 replaces this with the real scrubber
/// (Steam IDs, player names, file paths, IPs) behind the same
/// contract. Until then drafts carry no collected data at all, so
/// there is nothing private to leak.
/// </summary>
internal sealed class PassThroughScrubber : IReportScrubber
{
    public void Scrub(ReportDraft draft) { /* stage 1 */ }
}
