# Phoenix Control Center

A native mod for FortressCraft Phoenix (1.00d, Unity 6000.2.7f2, HDRP 17.2): one menu for the game's own graphics. Version **0.2.1 Public Edition**, stable. **Project author: Ridas.** Steam Workshop item: [3861377380](https://steamcommunity.com/sharedfiles/filedetails/?id=3861377380).

| Category | Controls |
| --- | --- |
| Reflections | Ground reflections, Floor intensity, Screen space reflections, Floor roughness filter, Capture specular |
| Spot Lights | Spotlight specular, Spot specular level, Spotlight highlight softness |
| Point Lights | Point specular, Point softness |
| Surface Lighting | Direct specular |
| Colors | Saturation, Contrast, Temperature, Tint, Hue shift |
| Lighting | Exposure comp., Indirect diffuse, AO intensity and radius, Sun intensity, color, shadows and softness, Contact shadows, intensity and distance |
| Atmosphere | Fog density, Volumetric fog, Fog color, Sky fog tint |
| Post Processing | Bloom, Film grain, Chromatic aberration, Depth of field, Tonemapping, with their amounts |

The rows of Reflections are always there and say when a value has no effect at the player's location. Any other row is shown only while the game uses that effect. Stored settings act as soon as a world is loaded. **Mod Enabled** at the top switches the whole mod off and on, a right click lets the player walk with the menu open. Share Settings and Restore Game Defaults are at the bottom of the menu. Global Illumination, Eye Adaptation and Natural Vision are in a separate mod, Phoenix Global Illumination. Both can run together.

## Install

1. Close the game.
2. **Remove or disable `InferSSD.PhoenixReflections`**, every version, also the Workshop item "Advanced Graphics Control Center" (0.3.3). It contains the same controls on the same key, and with both active effects are applied twice.
3. Unpack the ZIP from [releases/stable/](releases/README.md) into `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\`, so that `Mods\InferSSD.PhoenixControlCenter\1\mod.config` exists.
4. Start the game, enable the mod and accept the game's plugin confirmation. Load a world.
5. Press **NumPad /** to open or close the menu.

Settings are in `%USERPROFILE%\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\PhoenixControlCenter`. To uninstall, delete the mod folder. Nothing else in the game is changed.

## Build and test

Needs the .NET 10 SDK, PowerShell 7, Python 3 and the installed game (default path in the csproj, or `-p:GamePath=…`). Run from the project root:

| Command | Checks | Time |
| --- | --- | --- |
| `pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<date>-<task>/tests` | plugin build and all offline tests | about 10 s |
| the same with `-GiProject <folder of Phoenix Global Illumination>` | also both mods together. Reads that project's exposure sources in place. Needed before packaging | about 10 s |
| `python -I tools/Package.py logs/<date>-<task>` | packages the tested DLL, refuses an existing version | seconds |
| `python -I tools/verify-releases.py` | all packages | seconds |
| `WorkshopUpdate check` (project `tools/WorkshopUpdate`) | the Steam Workshop item, changes nothing. `plan` and `publish` only on the owner's request | seconds |

Reference results of 0.2.1: ten light and settings suites, menu window 67, host 96, comparison with 0.3.17 890 frames, share, loader and public audit 79, text widths 392, both mods together 9 (with GI 0.1.5). No failures.

## Documents

[Architecture and HDRP ownership](docs/ARCHITECTURE.md) · [Known issues](docs/KNOWN_ISSUES.md) · [Status](PROJECT_STATUS.md) · [Resume here](PROJECT_RESUME.md) · [Workshop material](releases/workshop/v0.2.1/PUBLISHING-LT.md) · [Handoff](AGENT_HANDOFF.md) · [Investigations](docs/research/README.md) · [Extraction manifest](docs/EXTRACTION_MANIFEST.md) · [Rules](AGENTS.md)
