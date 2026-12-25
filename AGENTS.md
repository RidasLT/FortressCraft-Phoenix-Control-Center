# Phoenix Control Center · agent instructions

Mandatory and permanent for every agent and contributor. Read [PROJECT_STATUS.md](PROJECT_STATUS.md), [AGENT_HANDOFF.md](AGENT_HANDOFF.md), [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) and [docs/KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md) before you change anything. Do not repeat an investigation that is recorded in [docs/research/](docs/research/README.md).

**Project author: Ridas.** Name Ridas as the author in every text, also in commits, Releases and Issues. AI assistants are tools, not authors. `InferSSD` is only the technical prefix of the mod ID. Do not present it as the author, and do not change the ID.

## Scope

One native FortressCraft Phoenix mod: a menu for the game's own reflections, spot and point lights, surface lighting, colors, lighting, atmosphere and post processing.

- Global Illumination, Eye Adaptation, Natural Vision and Live Tuning belong to the separate project Phoenix Global Illumination. Do not add them here and do not change that project.
- Write only the HDRP properties listed under "HDRP ownership" in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md). Adding one needs a check against Phoenix Global Illumination.
- Keep the camera hook in `Awake()` of `src/Mod.cs`. Eye Adaptation of the other mod depends on it.
- Use only Phoenix's own `FortressCraftMod` loader. No BepInEx, Harmony, injection or extra loader.
- Do not add features, frameworks, package managers, CI or solutions without the owner's request. Do not fix unrelated defects in passing. Record them in PROJECT_STATUS.md.
- This project must build, package and run without any file of another project. The one optional exception is `-GiProject` in the tests, which only reads.

## GLOBAL PROJECT MAINTENANCE · directory structure

| Path | Use |
| --- | --- |
| `src/` | Mod source and `mod.config` |
| `tests/` | Offline tests |
| `tools/` | Packaging, release check, repository check, Workshop tool |
| `.github/workflows/` | One workflow, `checks.yml`. No publishing, no secrets, no self-hosted runner |
| `docs/`, `docs/technical/`, `docs/testing/`, `docs/workshop/`, `docs/design/` | Current documentation and the approved visual reference. Start at `docs/README.md`. Update pages, do not add reports. |
| `docs/images/` | Optimised pictures for the README, with their origin in `docs/images/README.md`. Artwork is never presented as a screenshot |
| `docs/research/` | Reports of completed investigations. Read-only, except `README.md` and `ENGINE_FACTS.md`. Paths inside the reports refer to the project where the work was done. |
| `docs/release/` | Sources of `STATUS.md`, `CHANGELOG.md` and the extra documents of the next package |
| `build/` | Generated output only. Never a release. Safe to delete. |
| `logs/<date>-<task>/` | Test and diagnostic logs. Keep `Player.log` private and out of the project. |
| `backups/<date>-<task>/` | Versioned backups with checksums. Create a new folder each time, never overwrite. |
| `archive/` | Retired code and plans, now the source of the predecessor 0.3.3. Never delete, never build into a package. |
| `releases/stable/`, `releases/testing/` | Ready-to-install packages, and nothing else |
| `releases/workshop/v<version>/` | Texts, pictures and instructions for the Steam Workshop. No package. |
| `docs/design/Steam-Workshop/` | Sources of the Workshop pictures. Own identity. Screenshots are genuine and unchanged, artwork is called artwork. |

No new files in the root except the existing documents. Create a directory only when it is needed. Never leave a package in `build/`, a task folder or temp.

## Releases and versioning

- Every package goes to `releases/testing/v<version>/`: the ZIP (`InferSSD.PhoenixControlCenter/1/{mod.config, plugin_InferSSD.PhoenixControlCenter.dll}`), `SHA256SUMS.txt`, `CHANGELOG.md` and `STATUS.md`. Further documents go to `extra/` in that folder.
- There is one edition, the Public Edition. It has no Diagnostics page, Live Tuning, command files, screenshots, benchmarks or agent interface. `tests/ShareTests/Public.cs` checks the built DLL.
- The mod has one Steam Workshop item, **3861377380** (https://steamcommunity.com/sharedfiles/filedetails/?id=3861377380), formerly "Advanced Graphics Control Center". Update it, never create another. Its cover belongs to the owner: no `SteamPreview.png` without a request. `tools/WorkshopUpdate` knows only this item. The item 3862933689 is Phoenix Global Illumination: never touch it.
- `src/mod.config` holds the Workshop description. The game sends it, the tags and the visibility to Steam with every upload.
- Each package has a unique version. Never overwrite, rebuild or edit an existing package. `tools/Package.py` refuses an existing version.
- To raise the version, change `<Version>` in the csproj, `Release.Version` in `src/settings/ShareCode.cs` and the description in `src/mod.config`. The manifest `<Version>` stays `1`, because it is the directory name.
- `releases/stable/` receives a version only after the owner has tested that exact package in the game and approved it. Copy it and verify the SHA-256. Never rebuild it.
- Run `python -I tools/verify-releases.py`, update [releases/README.md](releases/README.md) and give the owner the exact absolute path.

## Git and GitHub

- Repository: https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center, owner `RidasLT`, branch `main`. It is **private** and stays private.
- Commit, push, tag, Release, Issues and settings need the owner's request each time. Never force-push, never rewrite pushed history, never change the global Git configuration, never touch another repository.
- Run `python tools/check-repository.py` before every commit and look at the staged files. ZIP, DLL, logs, backups, settings, saves, tokens and personal data never go into Git.
- A tag stands only on the exact source of that version: `v0.1.0`, `v0.2.0`, `v0.2.1`, `legacy-0.3.3`. Release files are the unchanged ZIPs from `releases/`. Never replace an asset.
- GitHub is not a complete backup: `logs/`, `backups/` and the older project exist only on the owner's PC.

## Backups

Before changing a released version, copy its source and tests to `backups/<date>-<task>/` with checksums. Git does not replace this: ignored files and packages are not in it. Before moving or deleting, make a verified copy and a list of old and new paths. Look at what a file contains before you delete it. Never delete unidentified files.

## Testing and verification

- Record a baseline before a change and run the same checks after it. Commands are in [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md), reference results in [docs/testing/README.md](docs/testing/README.md). Report exact numbers, failures and everything not verified.
- Never lower a test to make it pass. `tests/HostTests/baseline-0.3.17*.txt` record the behaviour of the combined 0.3.17. Replace a line only for a wanted change of behaviour and say so in the changelog.
- A changed list of shared settings needs a new schema number (`ShareCode.Schema`) and a new `tests/ShareTests/schema-<n>.txt`.
- Keep simulated, offline, community and live results apart. Do not call a version working or stable without live evidence and the owner's confirmation.
- Most sources use CRLF. Edit them as bytes. Git Bash `sed` strips CRLF.

## Owner rules

- Never launch the game or Steam, start Unity, use AI Computer Use, automate the desktop, or use virtual machines or Windows Sandbox without explicit authorization.
- Never modify native game files, other mods, other projects, player saves or Steam Workshop items other than 3861377380. That one only on the owner's request.
- Do not install into the game's `Mods` folder without authorization. By default the owner installs the ZIP.
- Do not commit, push, publish or upload without authorization. Do not copy game code, Unity package sources or other proprietary files into the project.
- Final reports are in Lithuanian, short, with exact paths.

## Agent coordination

- Before writing, check for another active agent: recently changed files outside `build/`, and running build or test processes. If one is active, do not change its files. Report and wait.
- Do not overwrite another agent's work.
- At the end of every task, update PROJECT_STATUS.md and AGENT_HANDOFF.md.
