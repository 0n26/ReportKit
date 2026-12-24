using System;
using ReportKit.Core;

namespace ReportKit.Modules.Transport;

/// <summary>
/// Stage 0 transport: sends nothing, logs what would be sent.
/// Stage 2 replaces this with HTTP to the ReportKit Worker behind
/// the same contract.
/// </summary>
internal sealed class NullTransport : IReportTransport
{
    public void Send(ReportDraft draft, Action<bool, string> onResult)
    {
        ReportKitPlugin.Log?.LogInfo(
            $"[ReportKit] Would send report: mod={draft.Mod.ModId} " +
            $"version={draft.Mod.Version} descriptionLength={draft.Description.Length} " +
            $"sections={draft.Sections.Count} (stage 0, nothing sent)");
        onResult(true, "stage 0: nothing sent");
    }
}
