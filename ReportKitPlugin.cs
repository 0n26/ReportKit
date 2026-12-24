using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using ReportKit.Core;
using ReportKit.Modules.Collection;
using ReportKit.Modules.Privacy;
using ReportKit.Modules.Transport;
using ReportKit.Modules.Triggers;
using ReportKit.Modules.Ui;
using UnityEngine;

namespace ReportKit;

/// <summary>
/// ReportKit: in-game bug reports for R.E.P.O. mods.
/// The player presses a hotkey, describes the bug, sees exactly what
/// will be sent, and sends it in one click — no GitHub account, no
/// hunting for LogOutput.log. Mod authors register through
/// <see cref="ReportKitApi"/>.
///
/// This class is only the composition root: it wires modules behind
/// core contracts (trigger -> window -> pipeline -> collectors ->
/// scrubber -> transport). New features are new modules, not edits
/// to existing ones. See README "Architecture".
///
/// Stage 0 skeleton: hotkey + confirmation window, null transport —
/// nothing is sent anywhere yet.
/// </summary>
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public class ReportKitPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "0n26.ReportKit";
    public const string PluginName = "ReportKit";
    public const string PluginVersion = "0.1.0";

    internal static ManualLogSource? Log { get; private set; }

    private void Awake()
    {
        Log = Logger;

        // Prevent the plugin from being deleted on scene switches.
        gameObject.transform.parent = null;
        gameObject.hideFlags = HideFlags.HideAndDontSave;

        var enabled = Config.Bind("General", "Enabled", true,
            "Enable the ReportKit report window hotkey.");
        var hotkey = Config.Bind("General", "ReportHotkey", KeyCode.F9,
            "Key that opens/closes the bug report window.");

        // --- Composition root: modules behind core contracts ---
        var pipeline = new ReportPipeline(
            collectors: new IReportDataCollector[]
            {
                new LogTailCollector(),
                new VersionsCollector(),
                new PluginListCollector(),
            },
            scrubber: new PassThroughScrubber(),
            transport: new NullTransport());

        var window = gameObject.AddComponent<ReportWindow>();
        window.Init(pipeline);

        var trigger = gameObject.AddComponent<HotkeyTrigger>();
        trigger.Init(hotkey, enabled);
        trigger.Triggered += window.Toggle;
        trigger.Start();
        // --- End composition ---

        // ReportKit registers itself: its own bugs are reportable too,
        // and the window is testable before any consumer mod integrates.
        ReportKitApi.Register(
            modId: PluginGuid,
            displayName: PluginName,
            version: PluginVersion,
            repositoryUrl: "https://github.com/0n26/ReportKit",
            logPrefix: "[ReportKit]");

        Logger.LogInfo($"[ReportKit] {PluginName} v{PluginVersion} loaded (stage 0 skeleton, " +
                       $"nothing is sent yet). Enabled={enabled.Value}, hotkey={hotkey.Value}");
        Logger.LogInfo($"[ReportKit] Game version={Application.version}, " +
                       $"Unity={Application.unityVersion}, platform={Application.platform}");
        LogApiSurface();
    }

    /// <summary>
    /// Built against GameLibs 0.4.4 while the live game is 0.5.4 /
    /// Unity 6: log the Unity surface the window depends on so a
    /// renamed/removed API shows up in the first user log.
    /// </summary>
    private void LogApiSurface()
    {
        Check(typeof(GUILayout), nameof(GUILayout.Window));
        Check(typeof(GUILayout), nameof(GUILayout.TextArea));
        Check(typeof(Input), nameof(Input.GetKeyDown));
        Check(typeof(Cursor), nameof(Cursor.lockState));
        Check(typeof(Cursor), nameof(Cursor.visible));
        Check(typeof(Screen), nameof(Screen.width));
    }

    private void Check(Type type, string member)
    {
        var found = type.GetMethod(member) != null ||
                    type.GetProperty(member) != null;
        if (found)
            Logger.LogInfo($"[ReportKit] API check OK: {type.Name}.{member}");
        else
            Logger.LogWarning($"[ReportKit] API check MISSING: {type.Name}.{member}");
    }
}
