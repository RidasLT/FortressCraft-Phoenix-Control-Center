# Phoenix Control Center

A native mod for FortressCraft Phoenix (1.00d, Unity 6000.2.7f2, HDRP 17.2): one menu for the game's own graphics. Version **0.1.0**, testing.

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

A row is shown only while the game uses that effect. Diagnostics is a read-only page of the light passes. Share Settings and Restore Game Defaults are at the bottom of the menu. Global Illumination, Eye Adaptation and Natural Vision are in a separate mod, Phoenix Global Illumination. Both can run together.

## Install

1. Close the game.
2. **Remove or disable `InferSSD.PhoenixReflections`**, every version, also the Workshop item "Advanced Graphics Control Center" (0.3.3). It contains the same controls on the same key, and with both active effects are applied twice.
3. Unpack the ZIP from [releases/testing/](releases/README.md) into `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\`, so that `Mods\InferSSD.PhoenixControlCenter\1\mod.config` exists.
4. Start the game, enable the mod and accept the game's plugin confirmation. Load a world.
5. Press **NumPad /** to open or close the menu. `Graphics >` switches to the other four categories.

Stored settings start to act when the menu is opened for the first time in a loaded world ([known issue](docs/KNOWN_ISSUES.md)).

Settings are in `%USERPROFILE%\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\PhoenixControlCenter`. To uninstall, delete the mod folder. Nothing else in the game is changed.

## Build and test

Needs the .NET 10 SDK, PowerShell 7, Python 3 and the installed game (default path in the csproj, or `-p:GamePath=…`). Run from the project root:

| Command | Checks | Time |
| --- | --- | --- |
| `pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<date>-<task>/tests` | plugin build and all offline tests | about 10 s |
| the same with `-GiProject <folder of Phoenix Global Illumination>` | also both mods together. Reads that project's exposure sources in place. Needed before packaging | about 10 s |
| `python -I tools/Package.py logs/<date>-<task>` | packages the tested DLL, refuses an existing version | seconds |
| `python -I tools/verify-releases.py` | all packages | seconds |

Reference results of 0.1.0: ten light and settings suites, host 41, comparison with 0.3.17 890 frames, share and loader 67, text widths 356, both mods together 9. No failures.

## Documents

[Architecture and HDRP ownership](docs/ARCHITECTURE.md) · [Known issues](docs/KNOWN_ISSUES.md) · [Status](PROJECT_STATUS.md) · [Handoff](AGENT_HANDOFF.md) · [Investigations](docs/research/README.md) · [Extraction manifest](docs/EXTRACTION_MANIFEST.md) · [Rules](AGENTS.md)
