using System;
using System.Collections.Generic;

namespace ReportKit.Core;

/// <summary>
/// The report flow, wired once by the composition root:
/// draft -> collectors -> scrubber -> transport.
/// Modules plug in behind contracts; the pipeline never changes
/// when a collector, scrubber or transport is added or replaced.
/// </summary>
internal sealed class ReportPipeline
{
    private readonly IReadOnlyList<IReportDataCollector> _collectors;
    private readonly IReportScrubber _scrubber;
    private readonly IReportTransport _transport;

    internal ReportPipeline(IReadOnlyList<IReportDataCollector> collectors,
        IReportScrubber scrubber, IReportTransport transport)
    {
        _collectors = collectors;
        _scrubber = scrubber;
        _transport = transport;
    }

    /// <summary>Preview lines for the confirmation window, in
    /// collector order. The window shows exactly what will be sent.</summary>
    internal IEnumerable<string> PreviewLines
    {
        get
        {
            foreach (var collector in _collectors)
                yield return collector.PreviewLine;
        }
    }

    internal void Submit(ReportDraft draft, Action<bool, string> onResult)
    {
        try
        {
            foreach (var collector in _collectors)
                collector.Collect(draft);
            _scrubber.Scrub(draft);
            _transport.Send(draft, onResult);
        }
        catch (Exception ex)
        {
            ReportKitPlugin.Log?.LogError($"[ReportKit] Report pipeline failed: {ex}");
            onResult(false, ex.Message);
        }
    }
}
