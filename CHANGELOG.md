# Changelog

## 0.1.0

Stage 0 skeleton. Nothing is sent anywhere yet.

- Public registration API for mod authors (`ReportKitApi.Register`).
- Configurable report hotkey (default F9) and in-game confirmation
  window: mod picker, bug description field, preview of report
  contents, Send/Cancel, Esc closes.
- Send currently only logs `[ReportKit] Would send report: ...`.
- Startup diagnostics: game/Unity versions and API surface checks,
  all logged with the `[ReportKit]` prefix.
