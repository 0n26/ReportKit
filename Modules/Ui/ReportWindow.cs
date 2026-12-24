using ReportKit.Core;
using UnityEngine;

namespace ReportKit.Modules.Ui;

/// <summary>
/// In-game report window (Unity IMGUI, no extra dependencies).
/// Depends only on core contracts: the mod registry snapshot and the
/// pipeline. Stage 0: Send runs the pipeline into the null transport.
/// </summary>
internal sealed class ReportWindow : MonoBehaviour
{
    private const int WindowId = 0x524B4954; // "RKIT"

    private ReportPipeline _pipeline = null!;
    private bool _open;
    private string _description = "";
    private int _selectedMod;
    private CursorLockMode _savedLockState;
    private bool _savedCursorVisible;

    internal bool IsOpen => _open;

    internal void Init(ReportPipeline pipeline) => _pipeline = pipeline;

    internal void Toggle()
    {
        if (_open) Close();
        else Open();
    }

    internal void Open()
    {
        _open = true;
        _savedLockState = Cursor.lockState;
        _savedCursorVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ReportKitPlugin.Log?.LogInfo("[ReportKit] Report window opened.");
    }

    internal void Close()
    {
        _open = false;
        Cursor.lockState = _savedLockState;
        Cursor.visible = _savedCursorVisible;
        ReportKitPlugin.Log?.LogInfo("[ReportKit] Report window closed.");
    }

    private void Update()
    {
        if (_open && Input.GetKeyDown(KeyCode.Escape))
            Close();
    }

    private void OnGUI()
    {
        if (!_open) return;

        var width = Mathf.Min(560f, Screen.width - 40f);
        var height = Mathf.Min(520f, Screen.height - 40f);
        var rect = new Rect((Screen.width - width) / 2f,
            (Screen.height - height) / 2f, width, height);
        GUILayout.Window(WindowId, rect, DrawWindow, "Report a bug — ReportKit");
    }

    private void DrawWindow(int id)
    {
        var mods = ReportKitApi.RegisteredMods;

        GUILayout.Label("Mod:");
        if (mods.Count == 0)
        {
            GUILayout.Label("No mods registered with ReportKit yet.");
            _selectedMod = -1;
        }
        else
        {
            _selectedMod = Mathf.Clamp(_selectedMod, 0, mods.Count - 1);
            for (var i = 0; i < mods.Count; i++)
            {
                var label = $"{mods[i].DisplayName} {mods[i].Version}";
                if (GUILayout.Toggle(_selectedMod == i, label) && _selectedMod != i)
                    _selectedMod = i;
            }
        }

        GUILayout.Space(8);
        GUILayout.Label("What happened?");
        _description = GUILayout.TextArea(_description, GUILayout.Height(90));

        GUILayout.Space(8);
        GUILayout.Label("The report will include:");
        GUILayout.Label("• Your description above");
        foreach (var line in _pipeline.PreviewLines)
            GUILayout.Label("• " + line);
        GUILayout.Label("Nothing is sent without pressing Send.");

        GUILayout.FlexibleSpace();
        GUILayout.BeginHorizontal();
        GUI.enabled = _selectedMod >= 0;
        if (GUILayout.Button("Send report", GUILayout.Height(32)))
            Send(mods[_selectedMod]);
        GUI.enabled = true;
        if (GUILayout.Button("Cancel", GUILayout.Height(32)))
            Close();
        GUILayout.EndHorizontal();
    }

    private void Send(ReportMod mod)
    {
        var draft = new ReportDraft(mod, _description);
        _pipeline.Submit(draft, (ok, message) =>
            ReportKitPlugin.Log?.LogInfo(
                $"[ReportKit] Report submit result: ok={ok}, {message}"));
        _description = "";
        Close();
    }
}
