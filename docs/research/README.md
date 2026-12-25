# Completed investigations

Reports from the project in which the Control Center was developed (`FortressCraft-Phoenix-Ultra-GI`). They are copies; only private paths were shortened. Paths, versions, file names and install steps inside them belong to that project. Their packages are not here.

| Report | Explains |
| --- | --- |
| [ENGINE_FACTS.md](ENGINE_FACTS.md) | Loader, camera callbacks, HDRP and input facts that the code relies on |
| [HIGHLIGHT_CONTROLS_LT.md](HIGHLIGHT_CONTROLS_LT.md) | How HDRP 17.2 computes specular light, and the two ways to control it. Base of `src/lights/` |
| [CC_0_1_LIVE_REFLECTIONS.md](CC_0_1_LIVE_REFLECTIONS.md) | First live test of the floor probes and SSR |
| [CC_0_2_1_HIGHLIGHTS.md](CC_0_2_1_HIGHLIGHTS.md) | Spotlight specular, floor roughness filter (`Highlights.cs`) |
| [CC_0_2_2_SPOT_SOFTNESS.md](CC_0_2_2_SPOT_SOFTNESS.md) | Private light buffer copy, minimum roughness (`SoftnessPass.cs`, `Softness.cs`) |
| [CC_0_2_3_REFINEMENT.md](CC_0_2_3_REFINEMENT.md) | Menu refinement |
| [CC_0_2_5_POINT_AND_CAPTURE.md](CC_0_2_5_POINT_AND_CAPTURE.md) | Point lights and the floor probe's camera (`Capture.cs`) |
| [CC_0_3_0_GRAPHICS.md](CC_0_3_0_GRAPHICS.md) | Per-camera HDRP bindings (`GraphicsPanel.cs`) |
| [CC_0_3_1_SHADOWS_AND_MARKERS.md](CC_0_3_1_SHADOWS_AND_MARKERS.md) | Shadow rows, default markers, controls removed by the owner |
| [CC_0_3_2_FOG_DENSITY.md](CC_0_3_2_FOG_DENSITY.md) | Fog density |
| [CC_0_3_3_SPOT_REPAIR.md](CC_0_3_3_SPOT_REPAIR.md) | Spot light regression and its repair (`SpotIntegration.cs`) |
