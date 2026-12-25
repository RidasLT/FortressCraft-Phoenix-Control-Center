# Development guide

**Project author: Ridas**

How to build, test, reproduce and package the mod. The overview and the installation are in the [README](../README.md) (Lithuanian), the design in [ARCHITECTURE](ARCHITECTURE.md), the rules in [AGENTS](../AGENTS.md).

## What a clone contains, and what it does not

| Needed for | In the repository | Must be installed separately |
| --- | --- | --- |
| Tests without the game: ten suites, host, sweep, menu, geometry | everything | .NET 10 SDK, Python 3 |
| Building the plugin, share and loader tests, text widths, Workshop tool | sources only | the game: its assemblies are referenced in place and never stored here |
| Coexistence test, required by `Package.py` | the test | a checkout of Phoenix Global Illumination, read only (`-GiProject`) |
| Installing the mod | – | the ZIP from the [Releases](https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center/releases) |

Folders that exist only on the author's PC: `build/`, `logs/`, `backups/`, the original of the menu concept in `docs/design/`, and the ZIP files in `releases/`. Documents name paths in them. That is where the raw data is, not a broken link.

## Build and test

Run from the project root. Needs the .NET 10 SDK, PowerShell 7, Python 3 and the installed game. The projects contain the author's game folder as the default. Set another one with the environment variable `GamePath` for all parts at once, or with `-p:GamePath=…` for one `dotnet build`.

| Command | Checks | Time on the author's PC |
| --- | --- | --- |
| `pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<date>-<task>/tests` | plugin build and all offline tests | about 15 s |
| the same with `-GiProject <folder of Phoenix Global Illumination>` | also both mods together | about 15 s |
| `python -I tools/Package.py logs/<date>-<task>` | packages the tested DLL, refuses an existing version | seconds |
| `python -I tools/verify-releases.py` | all packages. A version without its ZIP is reported as not checked | seconds |
| `python tools/check-repository.py` | tracked files: links, privacy, versions, Public Edition | seconds |
| `WorkshopUpdate check` (project `tools/WorkshopUpdate`) | the Workshop item, changes nothing. `plan` and `publish` only on the author's request | seconds |

Without the game, for example on GitHub:

```powershell
foreach ($p in 'Suites','HostTests','MenuTests') { dotnet build "tests/$p" -c Release -p:GiProject= }
dotnet build/bin/HostTests/Release/net10.0/HostTests.dll host
dotnet build/bin/HostTests/Release/net10.0/HostTests.dll sweep tests/HostTests/baseline-0.3.17.txt
dotnet build/bin/MenuTests/Release/net10.0/MenuTests.dll
python tests/menu/geometry.py
```

Reference results are in [testing](testing/README.md).

## Reproduce the released DLLs

The .NET SDK writes the Git commit number into a DLL that is built inside a repository, so its hash differs from the released one. Without that number the result is byte-identical. Checked on 2026-12-25 with .NET SDK 10 from a clean clone of each tag:

| Tag | Command | SHA-256 of the DLL |
| --- | --- | --- |
| `v0.2.1` | `dotnet build src -c Release -p:IncludeSourceRevisionInInformationalVersion=false` | `CA35855C54A2B4557D48A3DDB99FF46083E6150A4D3522C817CE5B963192CEFB` |
| `v0.2.0` | the same | `F4597AA6…A75E`, in full in the [checksums](../releases/testing/v0.2.0/SHA256SUMS.txt) |
| `v0.1.0` | the same | `7C9A47CF…DCCC`, in full in the [checksums](../releases/testing/v0.1.0/SHA256SUMS.txt) |
| `legacy-0.3.3` | in [archive/README](../archive/README.md) | `CD64CA4955117413547CD560D1624299DD027348DAB9BA437FD257A1C0A8FC01` |

**Never replace a released package with a rebuilt one**, even if the hash of the DLL is the same.

## Next version

1. Get the author's request. Make a backup in `backups/<date>-<task>/` and run the tests as a baseline.
2. Change `<Version>` in `src/PhoenixControlCenter.csproj`, `Release.Version` in `src/settings/ShareCode.cs` and the version in the description of `src/mod.config`. The manifest `<Version>` stays `1`: it is the folder name.
3. Write `docs/release/STATUS.md` and `CHANGELOG.md`, run all tests with `-GiProject`, package, verify.
4. The author tests that exact ZIP in the game. Only after the approval it is copied to `releases/stable/`.

## Git workflow

- The repository is **private** and has one branch, `main`. Small commits with a plain description of the real change. No force-push, no rewritten history.
- Before a commit: the tests that the change touches, then `python tools/check-repository.py`.
- Files are stored byte for byte (`* -text`). Do not switch line-ending conversion on: most sources use CRLF.
- A version gets a tag on the exact source it was built from, and a GitHub Release with the unchanged ZIP from `releases/`. ZIP files are not committed.
- Commit, push, tag and Release need the author's request each time.
- The first commits are snapshots: before 2026-12-25 the project had no version control, only checksummed backups. Their messages say so.

## GitHub Actions

[checks.yml](../.github/workflows/checks.yml) uses GitHub's own machines, read-only rights and no secrets of the author.

| Job | Runs |
| --- | --- |
| Repository | `tools/check-repository.py` |
| Tests | the part without the game, on Windows |
| Packages | downloads the ZIPs of the Releases and runs `tools/verify-releases.py` against the checksums in Git |

It does **not** build the plugin and tests no picture and no GPU: that needs the installed game. Never put game assemblies into the repository or into an artifact for this.
