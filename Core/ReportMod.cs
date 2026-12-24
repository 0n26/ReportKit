namespace ReportKit.Core;

/// <summary>
/// One mod registered with ReportKit. Created by the mod author through
/// <see cref="ReportKitApi.Register"/>.
/// </summary>
public sealed class ReportMod
{
    internal ReportMod(string modId, string displayName, string version,
        string repositoryUrl, string logPrefix)
    {
        ModId = modId;
        DisplayName = displayName;
        Version = version;
        RepositoryUrl = repositoryUrl;
        LogPrefix = logPrefix;
    }

    /// <summary>Stable unique id of the mod, e.g. "0n26.TruckRetry".
    /// Used as the routing key on the ReportKit backend.</summary>
    public string ModId { get; }

    /// <summary>Human-readable name shown in the report window.</summary>
    public string DisplayName { get; }

    /// <summary>Mod version at registration time, e.g. "0.2.3".</summary>
    public string Version { get; }

    /// <summary>Public repository URL reports can become issues in.</summary>
    public string RepositoryUrl { get; }

    /// <summary>Log line prefix of the mod, e.g. "[TruckRetry]".
    /// Used to highlight the mod's own lines in the collected log tail.</summary>
    public string LogPrefix { get; }
}
