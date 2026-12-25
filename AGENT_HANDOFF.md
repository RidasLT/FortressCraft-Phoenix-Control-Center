# Handoff

**Project author: Ridas.** State on 2026-12-25: **0.2.1 Public Edition is stable; the owner tested the Reflections repair. It is published in Workshop item 3861377380 and verified. The project is in the private repository https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center.**

## What was done

Private GitHub repository:

- Git was started on 2026-12-25. The sources of 0.1.0, 0.2.0 and 0.2.1 were imported from the checksummed backups, one commit each, and carry the tags. Every imported file was compared with its backup. The released DLLs were rebuilt byte-identically from clean clones.
- `archive/control-center-0.3.3/` holds the source of the predecessor, copied from the older project, which was only read.
- New: Lithuanian README, `docs/SETTINGS.md`, `docs/DEVELOPMENT.md`, `docs/LESSONS_LEARNED.md`, `docs/technical/`, `docs/testing/`, `docs/workshop/`, `docs/images/`, `tools/check-repository.py`, `.github/workflows/checks.yml`.
- `tools/verify-releases.py` reports a version without its ZIP as not checked, because a clone has no ZIP files. `--all` makes that a failure. Nothing in `src/` and `tests/` was changed.

Stable release and Workshop:

- The approved ZIP was copied to `releases/stable/v0.2.1`. `src/mod.config` now holds the owner's Workshop text, so it differs from the ZIP. `tests/ShareTests` and `tools/Package.py` follow it: author Ridas, Public, eleven sections, one allowed link.
- `tools/WorkshopUpdate` checks and updates the one item of this mod. It published the update; `fetch` downloads the public content for comparison (`logs/2026-12-25-workshop/`).
- Old item and project state: `backups/2026-12-25-workshop-3861377380-before/`.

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

1. A test of the Workshop version in the game as a subscriber.
2. A full live test together with Phoenix Global Illumination.

## Practical notes

- `tests/Run-Tests.ps1` builds the DLL that `tools/Package.py` packages. Do not build `src/` again between the two.
- `tools/Package.py` needs a test run with `-GiProject`.
- Inside a Git repository the SDK writes the commit number into the DLL. That is harmless, but the hash is reproducible only as described in [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md).
- The Workshop description is part of `src/mod.config`. A changed description means a new package version, or a separately approved `mod.config` as in the GI release.
