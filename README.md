# ReportKit

**In-game bug reports for R.E.P.O. mods.** The player presses a hotkey,
describes the bug, sees exactly what will be sent, and sends it in one
click — no GitHub account, no hunting for `LogOutput.log`.

> Status: **stage 0 skeleton (v0.1.0)**. The hotkey and confirmation
> window work, but nothing is sent anywhere yet. Sending, the backend
> and mod integrations are in development.

## How it will work

1. A mod author adds ReportKit as a dependency and registers the mod
   with one API call.
2. The player presses **F9** (configurable) in game, picks the mod if
   several are registered, writes what happened, and sees a preview of
   the report contents.
3. The report — description, last ~500 lines of `LogOutput.log` with
   private data scrubbed (Steam IDs, names, paths, IPs), game/BepInEx/
   mod versions, installed plugin list — goes to a shared backend with
   rate limits, deduplication and a moderation queue.
4. The author chooses delivery at registration: reports become GitHub
   issues in their repository after automated checks, or stay on the
   server for review. New reports notify the author via Discord webhook.

Nothing is ever sent silently: only the explicit Send button, with a
preview of the exact contents.

## For mod authors

Reference `ReportKit.dll`, declare the dependency, register in `Awake`:

```csharp
[BepInDependency("0n26.ReportKit")]
[BepInPlugin("0n26.TruckRetry", "TruckRetry", "0.2.3")]
public class TruckRetry : BaseUnityPlugin
{
    private void Awake()
    {
        ReportKit.ReportKitApi.Register(
            modId: "0n26.TruckRetry",
            displayName: "TruckRetry",
            version: "0.2.3",
            repositoryUrl: "https://github.com/0n26/TruckRetry",
            logPrefix: "[TruckRetry]");
    }
}
```

## Configuration

`BepInEx/config/0n26.ReportKit.cfg`:

| Option | Default | What it does |
| --- | --- | --- |
| `Enabled` | `true` | Enable the report window hotkey. |
| `ReportHotkey` | `F9` | Key that opens/closes the report window. F9 is rarely bound by the game or other mods; rebind if it conflicts. |

Requires BepInExPack for R.E.P.O. with `HideManagerGameObject = true`
under `[Chainloader]` in `BepInEx/config/BepInEx.cfg`.

## Building from source

Requires the .NET SDK 9:

```
dotnet build -c Release
# -> bin/Release/netstandard2.1/ReportKit.dll
```

## License

MIT — see [LICENSE](LICENSE).
