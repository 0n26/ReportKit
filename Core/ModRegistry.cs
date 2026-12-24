using System;
using System.Collections.Generic;

namespace ReportKit.Core;

/// <summary>
/// Core registry of mods that can receive reports. Thread-safe;
/// registration is idempotent per modId. Modules read the registry
/// through <see cref="Snapshot"/>, never mutate it directly.
/// </summary>
internal static class ModRegistry
{
    private static readonly List<ReportMod> Mods = new();
    private static readonly object Gate = new();

    internal static IReadOnlyList<ReportMod> Snapshot
    {
        get { lock (Gate) return Mods.ToArray(); }
    }

    internal static ReportMod Register(string modId, string displayName,
        string version, string repositoryUrl, string logPrefix)
    {
        if (string.IsNullOrWhiteSpace(modId))
            throw new ArgumentException("modId must not be empty", nameof(modId));

        lock (Gate)
        {
            foreach (var existing in Mods)
            {
                if (existing.ModId == modId)
                {
                    ReportKitPlugin.Log?.LogWarning(
                        $"[ReportKit] Duplicate registration ignored: {modId}");
                    return existing;
                }
            }

            var mod = new ReportMod(modId, displayName ?? modId,
                version ?? "?", repositoryUrl ?? "", logPrefix ?? "");
            Mods.Add(mod);
            ReportKitPlugin.Log?.LogInfo(
                $"[ReportKit] Registered mod: {mod.DisplayName} {mod.Version} ({mod.ModId})");
            return mod;
        }
    }
}
