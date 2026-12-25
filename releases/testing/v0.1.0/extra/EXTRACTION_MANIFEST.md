# Extraction manifest

Version 0.1.0, extracted on 2026-12-24 from `FortressCraft-Phoenix-Ultra-GI`, combined version 0.3.17 (`AstraF11/Cave0317`). A few project files that had already been written for a separate mod come from `FortressCraft-Phoenix-Global-Illumination` 0.1.0. Neither project was changed. [EXTRACTION_MANIFEST.csv](EXTRACTION_MANIFEST.csv) lists every file except the two manifest files, with its origin and the SHA-256 of both copies. Documents written for this project carry no hash. It describes the state of 0.1.0 and is not updated for later versions.

| Class | Files | Meaning |
| --- | ---: | --- |
| identical | 8 | Byte-identical to the source |
| renamed | 9 | Only namespaces and the log call replaced, by a mechanical list |
| adapted | 40 | Changed for the smaller scope, the new identity or the new paths |
| new | 25 | Written for this project |

## Origins

| Here | From |
| --- | --- |
| `src/lights/`, `src/graphics/`, `src/settings/`, `src/menu/`, `src/Mod.cs` (`Host.cs`) | `Cave0317/src`, `AstraF11/src/Override.cs` |
| `src/ModLog.cs`, `Directory.Build.props`, `tools/`, `tests/Run-Tests.ps1`, `tests/ShareTests/Loader.cs` | Phoenix Global Illumination 0.1.0 |
| `tests/Suites/`, `tests/menu/geometry.py` (`layout.py`), `tests/ShareTests/` | `Cave0317/tests`, `Cave0317/ShareTests` |
| `tests/HostTests/` | New. Its two baselines are the recorded output of the unchanged 0.3.17 sources |
| `docs/research/`, `docs/design/` | Reports 0.1–0.3.3, the highlight study, the approved menu reference |

In `src/lights/` all nine files are the 0.3.17 code: seven differ only in names, `Controls.cs` and `SoftnessPass.cs` also in the log prefix and two pass names.

## Left out

| Component | Files in 0.3.17 |
| --- | --- |
| Global Illumination engine, shaders, bundle | `Cave0317/GI`, `Cave0317/PhoenixUltraGI`, shader builder, bundle readers |
| Eye Adaptation | `EyeAdaptation.cs`, `EyeModel.cs`, `EyeGuard.cs`, `ExposureHistory.cs`, `ExposureReader.cs` |
| Natural Vision | `NaturalVision.cs`, `VisionModel.cs`, `SceneMeter.cs` |
| Live Tuning | `LiveHost.cs`, `LiveSession.cs`, `tools/PhoenixLive` |
| Parts of kept files | GI and Eye rows, GI View, module adapter (`Integration`, `HighlightIntegration`), GI share scopes, import of older settings formats |
| Tests of the above | `EyeTests`, GI acceptance, reference and diagnosis tools, comparisons with earlier source folders |
| Not needed | Earlier source folders, GI 0.3–0.6 probes, releases, logs, archives, Workshop files, Unity caches, four engine knowledge pages (their valid facts are in `docs/research/ENGINE_FACTS.md`) |

## Dependencies

| Needed for | Dependency |
| --- | --- |
| Running | The game. The DLL refers only to its own assemblies: `Assembly-CSharp`, `UnityEngine.CoreModule`, `UIElementsModule`, `TextRenderingModule`, `IMGUIModule`, `Unity.RenderPipelines.Core.Runtime`, `HighDefinition.Runtime`, `netstandard` |
| Building and testing | .NET 10 SDK, PowerShell 7, Python 3, the installed game (assemblies read in place, never copied) |
| Coexistence test only | A folder of Phoenix Global Illumination, given as a parameter and only read |

No file of the original project is needed. `tests/ShareTests` checks that no source names it.
