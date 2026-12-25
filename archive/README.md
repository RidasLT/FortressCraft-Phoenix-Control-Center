# Archive

**Project author: Ridas**

Retired code, kept for reference. Nothing here is built, tested or packaged with the current mod.

## `control-center-0.3.3/`

The source of **Advanced Graphics Control Center 0.3.3** (`InferSSD.PhoenixReflections`), the predecessor that was in Workshop item 3861377380 until 0.2.1 replaced it on 2026-12-25. Copied unchanged from the older project `FortressCraft-Phoenix-Ultra-GI`, where it was `AstraF11/SpotRepair` and `AstraF11/src`. The package is the Release [`legacy-0.3.3`](https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center/releases/tag/legacy-0.3.3).

| Useful for | Where |
| --- | --- |
| The read-only **Diagnostics** page of the development versions, removed from the Public Edition in 0.2.0 | `SpotRepair/src/Pages.cs`. Its last version is `src/menu/Pages.cs` at tag `v0.1.0` |
| The spot light repair on which `src/lights/SpotIntegration.cs` is based | `SpotRepair/src/SpotIntegration.cs`, [report](../docs/research/CC_0_3_3_SPOT_REPAIR.md) |
| Rows that were removed from later versions | [reports 0.3.0 to 0.3.2](../docs/research/README.md) |

Its version number is higher than 0.2.1, but it is **older**: numbering started again at 0.1.0 when the combined mod was split. Never install both, they use the same key and change the same values.

**Rebuild.** The DLL holds the path of its original folder, so the path has to be mapped, and Git data has to stay out. Then the result is byte-identical to the released DLL, SHA-256 `CD64CA4955117413547CD560D1624299DD027348DAB9BA437FD257A1C0A8FC01`:

```powershell
$here = (Resolve-Path archive/control-center-0.3.3).Path
dotnet build archive/control-center-0.3.3/SpotRepair/src -c Release -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false "-p:PathMap=$here=E:\AI-Projects\FortressCraft-Phoenix-Ultra-GI\AstraF11"
```

## Not in this repository

The versions 0.1.0 to 0.3.2 of that line and the combined test builds 0.3.4 to 0.3.17 stay in the older project on the author's PC. 0.3.3 contains what was kept of the former. The latter mixed this mod with Global Illumination: their engine lives on in the separate project [Phoenix Global Illumination](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination). **Live Tuning** was never part of the Control Center.
