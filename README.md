# MuSh-Stopper 1.0.0.999 for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/system-utilities/utilities/mush-stopper
- Original author(s): Fripsy
- Licence: Freeware (per the original extension listing).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Clean-room 1.39 rebuild of MuSh-Stopper (author frixy, version 1.0.0.1): stops external applications launched by MultiShortcut when MediaPortal exits.

## Status

| Item | Value |
|---|---|
| Version | 1.0.0.999 |
| Package | `MuShStopper-1.0.0.999.mpe1` |
| Target | AnyCPU, .NET 4.7.2, MediaPortal 1.39 |
| Build | 0 errors |
| Runtime | MediaPortal 1.39 x64 loads and starts plugin; configured process is terminated on graceful client exit (log line `MuSh-Stopper: stopped process ...`) |
| MPE1 probe | Preflight PASS; install/uninstall probe OK |
| Package GUID | `d2e3b0b9-7a1e-4e77-bb54-2b9b4c7d8a10` (new; original package was unavailable) |

## Behaviour

- Process plugin with setup form; process names stored in `MediaPortal.xml` section `mushstopper`, key `processes`, separated by `;`.
- On MediaPortal stop, matching processes (case-insensitive, `.exe` suffix optional) are killed and logged.
