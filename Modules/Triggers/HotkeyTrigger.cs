using System;
using BepInEx.Configuration;
using ReportKit.Core;
using UnityEngine;

namespace ReportKit.Modules.Triggers;

/// <summary>
/// Opens the report window on a configurable hotkey (default F9:
/// rarely bound by the game or other mods, still easy to reach
/// mid-run). Polls in Update via a tiny MonoBehaviour host.
/// </summary>
internal sealed class HotkeyTrigger : MonoBehaviour, IReportTrigger
{
    private ConfigEntry<KeyCode> _hotkey = null!;
    private ConfigEntry<bool> _enabled = null!;
    private bool _running;

    public event Action? Triggered;

    internal void Init(ConfigEntry<KeyCode> hotkey, ConfigEntry<bool> enabled)
    {
        _hotkey = hotkey;
        _enabled = enabled;
    }

    public void Start() => _running = true;
    public void Stop() => _running = false;

    private void Update()
    {
        if (!_running || !_enabled.Value) return;
        if (Input.GetKeyDown(_hotkey.Value))
            Triggered?.Invoke();
    }
}
