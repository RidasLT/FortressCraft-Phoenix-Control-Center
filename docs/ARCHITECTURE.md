# Architecture

## Identity

| Item | Value |
| --- | --- |
| Mod ID, folder | `InferSSD.PhoenixControlCenter/1` |
| Plugin | `plugin_InferSSD.PhoenixControlCenter.dll`, one `FortressCraftMod`: `PhoenixControlCenterMod` |
| Settings folder | `persistentDataPath/PhoenixControlCenter` |
| Settings files | `lights-v1.cfg`, `graphics-v1.cfg`, `share-undo.cfg` |
| Share code | `PCC1-…`; schema 1, 48 settings, list fingerprint in `tests/ShareTests/schema-1.txt` |
| Menu key | NumPad / |
| Log prefix | `[PhoenixCC]` |

## Parts

| Folder in `src/` | Role |
| --- | --- |
| `Mod.cs` | Loader entry, camera hooks, menu lifecycle |
| `menu/` | `Contract.cs` (rows and sections), `Pages.cs` (light categories and Diagnostics), `Surface.cs` (UI Toolkit window) |
| `lights/` | `Reflections` is the backend of the light categories. `Controls`: floor probes, SSR and direct specular. `Highlights`: spot specular and probe filter. `SoftnessPass`, `Capture`, `Softness`, `Intensity`, `SpotIntegration`: a corrected private copy of HDRP's light buffer. `Override`: a value that yields to other writers |
| `graphics/` | `GraphicsPanel` binds rows to HDRP for one camera. `GraphicsSetup` and `ShadowOptions` define the four graphics categories |
| `settings/` | `GraphicsState` and `Preferences` (files), `Share`, `ShareCode`, `ShareItems` |

**Graphics categories.** At `beginCameraRendering` the bindings write the changed values into the player camera's HDRP volume stack and the sun. At `endCameraRendering`, and again as a safety at `endContextRendering`, they restore what was there. A setting without an override writes nothing. If another writer changed the value in between, its value stays and that binding is suspended.

**Light categories.** Floor probe weight and strength, the probe filter and two camera frame settings are held until they are reset, and yield when the game changes them. `affectSpecular` of spot lights is changed only during a render context. Point, spot and capture strength and softness change only a private copy of `_LightDatas`, bound for the player camera or the floor probe and released after it. `SoftnessPass` first checks the SHA-256 of the game's HDRP DLL and the layout of the light records. After a game update that changes HDRP, those rows stay hidden until the values in the source are verified again.

## HDRP ownership

| Property | This mod | Phoenix Global Illumination |
| --- | --- | --- |
| `Exposure.compensation` | writes per camera | reads |
| `Exposure`: mode, adaptationMode, histogramUseCurveRemapping, curveMap, limit curves, adaptation speeds, histogramPercentages | – | writes per camera |
| `ColorAdjustments`: saturation, contrast, hueShift. `WhiteBalance`: temperature, tint | writes per camera | – |
| `ColorCurves`: lumVsSat, master. `ShadowsMidtonesHighlights`: shadows, start, end | – | writes per camera |
| `IndirectLightingController.indirectDiffuseLightingMultiplier`; `ScreenSpaceAmbientOcclusion`: intensity, radius | writes per camera | – |
| `ContactShadows`: enable, opacity, maxDistance | writes per camera | – |
| `Fog`: enabled, meanFreePath, enableVolumetricFog, color, tint | writes per camera | reads |
| `Bloom`: intensity, threshold. `FilmGrain`: intensity, response. `ChromaticAberration.intensity`. `DepthOfField`: focusMode, focusDistance. `Tonemapping.mode` | writes per camera | – |
| Sun: color, `lightDimmer`, `shadowDimmer`, `softnessScale` | writes per camera | reads the native values in `Update` |
| Camera frame settings SSR and DirectSpecularLighting; `PlanarReflectionProbe` weight, multiplier, roughReflections; `affectSpecular` of spots; private `_LightDatas` copy | writes | – |

No property is written by both. `tests/ShareTests` checks which HDRP components and which `Exposure` member the built DLL refers to. `tests/HostTests/Coexist.cs` runs both mods and compares the written sets.

## Compatibility with Phoenix Global Illumination

Checked with its 0.1.0 sources on 2026-12-24.

- **Order of Exposure comp.** Eye Adaptation reads `compensation` in its `beginCameraRendering` hook and builds its curves from it. HDRP subtracts the compensation later. If this mod wrote it after that hook, dark places would get the wrong exposure: up to 4 EV in the simulation. The game's loader creates every plugin component first and calls `Register()` afterwards. The GI mod hooks the camera in `Register()`, this mod in `Awake()`, so this mod is always first, whatever the mod order. That is the order of the combined 0.3.17. The callback does nothing until the mod is registered and the menu has been opened.
- `beginContextRendering`, which the GI project's documents suggest for this, does not work: HDRP rebuilds the volume stack of each camera after it.
- **Result.** For 60 random configurations of all settings of both mods, in both load orders, every HDRP value in each of 110 frames equals the combined 0.3.17.
- **Color.** Saturation, contrast and white balance here, and Natural Vision there, use different HDRP components. HDRP combines them in one grading table, as in 0.3.17.
- **Bloom.** Light Recovery Glare is a colour curve, not bloom. Neither mod touches the other's values.
- **Light.** GI is added to the image before exposure, color grading and bloom, so those settings also act on it. GI reads the sun and the lamps in `Update`, when this mod has nothing applied.
- **Menus.** NumPad / here, NumPad * there. Only one can be open, because both take the game's text input.
- **Restore Game Defaults, Share Settings and files** are separate. Codes of one mod are refused by the other.

## Tests

| Part | What it runs |
| --- | --- |
| `tests/Suites` | Light backends and settings with small doubles, one process per suite |
| `tests/HostTests` | The real `Mod.cs`, settings and backends with doubles of Unity, HDRP and the game. `sweep` compares every graphics setting with `baseline-0.3.17.txt`. `coexist` adds the GI mod's exposure sources |
| `tests/ShareTests` | Share Settings, `mod.config`, menu and the built DLL with the game's own assemblies |
| `tests/menu` | Window geometry |

The two baselines were recorded once by compiling the unchanged 0.3.17 graphics and exposure sources with the same doubles (`HostTests record`). The doubles do not render: pixels, the light pass on the GPU and the UI Toolkit window are not covered offline.
