using System;

namespace ReportKit.Core;

/// <summary>
/// A way to start a report: hotkey today, auto-send on error later.
/// A trigger only raises <see cref="Triggered"/>; what happens next
/// (window, silent send) is wired by the composition root.
/// </summary>
public interface IReportTrigger
{
    event Action? Triggered;
    void Start();
    void Stop();
}

/// <summary>
/// One piece of report data: log tail, versions, plugin list, ...
/// New data in reports = new collector, no core changes.
/// <see cref="PreviewLine"/> is what the confirmation window lists.
/// </summary>
public interface IReportDataCollector
{
    string SectionName { get; }
    string PreviewLine { get; }
    void Collect(ReportDraft draft);
}

/// <summary>
/// Removes private data (Steam IDs, names, paths, IPs) from a draft
/// before transport. Runs after collection, before preview/send.
/// </summary>
public interface IReportScrubber
{
    void Scrub(ReportDraft draft);
}

/// <summary>
/// Delivers a finished draft: null transport at stage 0, HTTP to the
/// ReportKit Worker later. Implementations must not throw into the
/// game loop; report failures through the log and the result.
/// </summary>
public interface IReportTransport
{
    void Send(ReportDraft draft, Action<bool, string> onResult);
}
