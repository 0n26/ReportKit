# ReportKit

**In-game bug reports for R.E.P.O. mods.** The player presses a hotkey,
describes the bug, sees exactly what will be sent, and sends it in one
click — no GitHub account, no hunting for `LogOutput.log`.

> Status: **stage 0 skeleton (v0.1.0)**. The hotkey and confirmation
> window work, but nothing is sent anywhere yet. Sending, the backend
> and mod integrations are the next stages — see the roadmap below.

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

## Architecture

ReportKit is modular from day one: new features are new modules
behind core contracts, not edits to existing code. Dependencies point
at the contracts in `Core/`; modules never reference each other.

```
ReportKitPlugin          composition root: wires everything, nothing else
Core/
  ReportKitApi           public registration API for mod authors
  ModRegistry            registered mods (thread-safe, idempotent)
  ReportMod              one registered mod
  ReportDraft            report being assembled (mod, description, sections)
  Contracts              IReportTrigger / IReportDataCollector /
                         IReportScrubber / IReportTransport
  ReportPipeline         draft -> collectors -> scrubber -> transport
Modules/
  Triggers/              HotkeyTrigger (F9); auto-send trigger later
  Ui/                    ReportWindow (IMGUI confirmation window)
  Collection/            log tail / versions / plugin list collectors
  Privacy/               scrubber: Steam IDs, names, paths, IPs
  Transport/             NullTransport (stage 0); HTTP to Worker later
```

Adding a feature means implementing one contract and registering the
module in the composition root (`ReportKitPlugin.Awake`):

- new report data → new `IReportDataCollector` (its `PreviewLine`
  appears in the confirmation window automatically);
- new way to start a report → new `IReportTrigger`;
- new delivery channel → new `IReportTransport`.

The backend mirrors this split later: intake, routing and delivery
are separate Worker modules behind the same report contract.

## Roadmap

- [x] **Stage 0** — skeleton: registration API, hotkey, confirmation
  window with description and preview. Sends nothing.
- [ ] **Stage 1** — report collection and privacy scrubber, tested on
  real logs.
- [ ] **Stage 2** — backend: report intake, mod registration and keys,
  rate limits, deduplication, moderation queue, web admin, Discord
  webhook notifications.
- [ ] **Stage 3** — delivery: approved reports become GitHub issues;
  server-side storage mode.
- [ ] **Stage 4** — integration into LateJoinRevived and TruckRetry,
  Thunderstore publication as a dependency package.
- [ ] **Stage 5** — live end-to-end test from the game to an issue.

Design decisions are recorded in [PLAN.md](PLAN.md) (Russian).

## Building from source

Requires the .NET SDK 9:

```
dotnet build -c Release
# -> bin/Release/netstandard2.1/ReportKit.dll
```

## License

MIT — see [LICENSE](LICENSE).
