# Architecture

**Project author: Ridas**

## Identity

| Item | Value |
| --- | --- |
| Mod ID, folder | `InferSSD.PhoenixControlCenter/1` |
| Plugin | `plugin_InferSSD.PhoenixControlCenter.dll`, one `FortressCraftMod`: `PhoenixControlCenterMod` |
| Settings folder | `persistentDataPath/PhoenixControlCenter` |
| Settings files | `lights-v1.cfg`, `graphics-v1.cfg`, `share-undo.cfg`, `mod-v1.cfg` (Mod Enabled, missing = ON), `menu-v1.cfg` (last category, by name) |
| Share code | `PCC1-…`; schema 1, 48 settings, list fingerprint in `tests/ShareTests/schema-1.txt` |
| Menu key | NumPad / |
| Log prefix | `[PhoenixCC]` |

## Parts

| Folder in `src/` | Role |
| --- | --- |
| `Mod.cs` | Loader entry, camera hooks, menu lifecycle |
| `menu/` | `Contract.cs` (rows and sections), `Pages.cs` (light categories), `MenuState.cs` (memory of category and scroll position, `MenuLife`: open, set aside, walking), `Layout.cs` (all dimensions), `Surface.cs` (UI Toolkit window) |
| `lights/` | `Reflections` is the backend of the light categories. `Controls`: floor probes, SSR and direct specular. `Highlights`: spot specular and probe filter. `SoftnessPass`, `Capture`, `Softness`, `Intensity`, `SpotIntegration`: a corrected private copy of HDRP's light buffer. `CaptureTrack`: whether the game still renders a floor probe. `Override`: a value that yields to other writers. `Retry`: three more attempts, two seconds apart |
| `graphics/` | `GraphicsPanel` binds rows to HDRP for one camera. `GraphicsSetup` and `ShadowOptions` define the four graphics categories |
| `settings/` | `MasterSwitch` (Mod Enabled), `GraphicsState` and `Preferences` (files), `Share`, `ShareCode`, `ShareItems` |

**Start.** `Tick` in `Mod.cs` waits until the player has spawned and the player camera is the main HDRP camera. If a stored setting differs from the game's value (`Preferences.Wanted`, `GraphicsPanel.Wanted`), it sets `activated` and queues the light settings with `section.Begin()`. The menu is not involved. Light settings wait for their target: floor probes for a probe, SSR and direct specular for a camera sample. A new camera or world starts the same way. With no stored setting the mod does nothing until the menu opens.

**Mod Enabled.** OFF releases everything through `ReleaseGraphics()`, clears `activated` and parks both backends: rows show stored values and are locked, nothing is written. Stored settings, an import and Restore Game Defaults still work on the files. ON activates again.

**Values that the game takes back.** `Controls.Sync` gives all held light values back when one of them was changed by the game, for example the SSR bit after a change of the quality settings. `Retry` applies them again at most three times for one camera, and again after another floor probe came into use. The same limit applies to a light pass that stopped.

**Menu.** `MenuLife` decides, without engine calls, when the menu takes input, is set aside (focus lost, pause screen, camera missing) or lets the player walk. While walking, the game's own `UIRules` switch building and interacting off. If the menu of another mod opens meanwhile, this one closes.

**Rows and resources.** The window makes its rows once, when a category is chosen. In Reflections every row is always supported: it shows the stored value, and `Reading.Note` says why the value does not act at the moment. Finding probes and captures only changes notes. A floor probe comes and goes as the player walks and is rendered every 1 to 4 frames, so never tie the existence of a row to it. In the other categories a row is hidden while the game does not use the effect.

**Graphics categories.** At `beginCameraRendering` the bindings write the changed values into the player camera's HDRP volume stack and the sun. At `endCameraRendering`, and again as a safety at `endContextRendering`, they restore what was there. A setting without an override writes nothing. If another writer changed the value in between, its value stays and that binding is suspended.

**Light categories.** Floor probe weight and strength, the probe filter and two camera frame settings are held until they are reset, and yield when the game changes them. `affectSpecular` of spot lights is changed only during a render context. Point, spot and capture strength and softness change only a private copy of `_LightDatas`, bound for the player camera or the floor probe and released after it. `SoftnessPass` first checks the SHA-256 of the game's HDRP DLL and the layout of the light records. After a game update that changes HDRP, the point and spot rows stay hidden and Capture specular has no effect until the values in the source are verified again.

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

Checked with its 0.1.5 sources on 2026-12-25 (0.1.0 on 2026-12-24). Adaptive Light Glare of 0.1.5 changes only the glow of plant materials, which this mod never touches.

- **Order of Exposure comp.** Eye Adaptation reads `compensation` in its `beginCameraRendering` hook and builds its curves from it. HDRP subtracts the compensation later. If this mod wrote it after that hook, dark places would get the wrong exposure: up to 4 EV in the simulation. The game's loader creates every plugin component first and calls `Register()` afterwards. The GI mod hooks the camera in `Register()`, this mod in `Awake()`, so this mod is always first, whatever the mod order. That is the order of the combined 0.3.17. The callback does nothing until the mod is registered and a setting is wanted or the menu is open.
- `beginContextRendering`, which the GI project's documents suggest for this, does not work: HDRP rebuilds the volume stack of each camera after it.
- **Result.** For 60 random configurations of all settings of both mods, in both load orders, every HDRP value in each of 110 frames equals the combined 0.3.17.
- **Color.** Saturation, contrast and white balance here, and Natural Vision there, use different HDRP components. HDRP combines them in one grading table, as in 0.3.17.
- **Bloom.** Light Recovery Glare is a colour curve, not bloom. Neither mod touches the other's values.
- **Light.** GI is added to the image before exposure, color grading and bloom, so those settings also act on it. GI reads the sun and the lamps in `Update`, when this mod has nothing applied.
- **Menus.** NumPad / here, NumPad * there. Only one takes input, because both use the game's text input.
- **Restore Game Defaults, Share Settings and files** are separate. Codes of one mod are refused by the other.

## Tests

| Part | What it runs |
| --- | --- |
| `tests/Suites` | Light backends and settings with small doubles, one process per suite |
| `tests/HostTests` | Part 0: menu rules, memory and layout. The rest: the real `Mod.cs`, settings and backends with doubles of Unity, HDRP and the game. `sweep` compares every graphics setting with `baseline-0.3.17.txt`. `coexist` adds the GI mod's exposure sources |
| `tests/ShareTests` | Share Settings, `mod.config`, menu, codes of released versions and the built DLL with the game's own assemblies. `Public.cs` is the audit of the Public Edition |
| `tests/MenuTests` | The real `Mod.cs` and the real window `Surface.cs` with a small stand-in for UI Toolkit, a mouse and the game's floor probe: base, room, away, 1 to 4 frames per capture. `-p:Old=1 -p:Src=<folder>` runs it with older sources |
| `tests/menu` | Window position, scrolling and slider steps |

The two baselines were recorded once by compiling the unchanged 0.3.17 graphics and exposure sources with the same doubles (`HostTests record`). The doubles do not render: pixels, the light pass on the GPU and the real UI Toolkit are not covered offline.
