using System.Collections.Generic;

namespace ReportKit.Core;

/// <summary>
/// Public API for mod authors. Reference ReportKit.dll, declare
/// [BepInDependency("0n26.ReportKit")] on your plugin and register once
/// in Awake:
///
/// <code>
/// ReportKitApi.Register(
///     modId: "0n26.TruckRetry",
///     displayName: "TruckRetry",
///     version: PluginVersion,
///     repositoryUrl: "https://github.com/0n26/TruckRetry",
///     logPrefix: "[TruckRetry]");
/// </code>
///
/// Registration is safe to call before or after ReportKit itself loads;
/// duplicate registrations of the same modId are ignored with a warning.
/// </summary>
public static class ReportKitApi
{
    /// <summary>All currently registered mods, in registration order.</summary>
    public static IReadOnlyList<ReportMod> RegisteredMods => ModRegistry.Snapshot;

    public static ReportMod Register(string modId, string displayName,
        string version, string repositoryUrl, string logPrefix) =>
        ModRegistry.Register(modId, displayName, version, repositoryUrl, logPrefix);
}
