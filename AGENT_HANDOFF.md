# Handoff

State on 2026-12-24: **0.1.0 is packaged for testing. Nothing is installed. Work stopped, waiting for the owner's test in the game.**

## What was done

The eight graphics categories of the combined build 0.3.17 were moved into this project. It is an extraction: no new graphics function, the same menu design. Every file and its origin is in the [manifest](docs/EXTRACTION_MANIFEST.md). Three things differ from 0.3.17 on purpose:

- The five shadow rows were a ninth tab, "Shadows". They are now the last rows of Lighting, because the approved menu has eight categories.
- The camera hook is added in `Awake()`, so this mod runs before Phoenix Global Illumination in every load order. The reason is in [ARCHITECTURE.md](docs/ARCHITECTURE.md).
- Own ID, settings folder, file format and share code. Older settings and codes are not read.

## Read before you change something

- [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md): parts, settings, HDRP ownership, compatibility.
- [docs/KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md): limits, open questions, constraints that earlier work paid for.
- [docs/research/README.md](docs/research/README.md): which report explains which part of the code.

## Next steps, each needs the owner's decision

1. Owner's test of 0.1.0 with the steps in `releases/testing/v0.1.0/STATUS.md`, alone and together with Phoenix Global Illumination.
2. If it passes and the owner approves it: copy the folder to `releases/stable/v0.1.0`, verify the SHA-256, update `releases/README.md`.
3. **Recommended next change:** let stored settings act without opening the menu. The cause is known (`activated` in `src/Mod.cs`), and `tests/HostTests/Host.cs`, part 3, already pins the present behaviour. Phoenix Global Illumination has the same defect.

## Practical notes

- `tests/Run-Tests.ps1` builds the DLL that `tools/Package.py` packages. Do not build `src/` again between the two.
- `tools/Package.py` needs a test run with `-GiProject`.
