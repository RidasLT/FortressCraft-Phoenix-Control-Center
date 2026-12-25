# Handoff

State on 2026-12-25: **the hotfix 0.2.1 Public Edition is packaged for testing, after 0.2.0 failed its live test. Nothing was installed, started, uploaded or committed.**

## What was done

Hotfix 0.2.1:

- Cause of the flicker and of the empty Reflections category: [docs/KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md). Facts about the floor probes: [docs/research/ENGINE_FACTS.md](docs/research/ENGINE_FACTS.md).
- `tests/MenuTests` runs the real window. It failed with the 0.2.0 sources (`logs/2026-12-25-hotfix/red-0.2.0.txt`) and passes now.
- Changed: `Capture.cs`, `CaptureTrack.cs` (new), `Reflections.cs`, `Highlights.cs`, `Pages.cs`, `Contract.cs`, small parts of `Surface.cs`, `Controls.cs`, `Mod.cs`. Checks in three suites follow the wanted behaviour, listed in the changelog.
- Phoenix Global Illumination was only read.

Version 0.2.0:

- The start defect of 0.1.0 was proven with the owner's logs and a failing test (`logs/2026-12-25-public/red-initialization.txt`), then repaired in `src/Mod.cs`.
- `MenuLife`, `MenuState`, `Layout`, `MasterSwitch` and the window follow Phoenix Global Illumination 0.1.5, where they passed in the game. They are own copies: the projects stay independent.
- The doubles in `tests/HostTests/Unity.cs` were extended, because the GI 0.1.5 sources no longer compiled with them. The recorded 0.3.17 baselines and share schema 1 are unchanged.

## Read before you change something

- [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md): start, Mod Enabled, menu, HDRP ownership, compatibility.
- [docs/KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md): limits, open questions, constraints that earlier work paid for.
- [docs/research/README.md](docs/research/README.md): which report explains which part of the code.

## Next steps, each needs the owner

1. Live test, 14 steps in `releases/testing/v0.2.1/STATUS.md`. Ask for `Player.log` only if a step fails, and keep it out of the project.
2. Approval of the description, the cover and the screenshots.
3. Approval of the exact ZIP as stable, then the private upload.

## Practical notes

- `tests/Run-Tests.ps1` builds the DLL that `tools/Package.py` packages. Do not build `src/` again between the two.
- `tools/Package.py` needs a test run with `-GiProject`.
- The Workshop description is part of `src/mod.config`. A changed description means a new package version, or a separately approved `mod.config` as in the GI release.
