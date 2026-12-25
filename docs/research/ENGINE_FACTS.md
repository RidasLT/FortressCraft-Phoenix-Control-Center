# Engine facts

Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Collected from earlier work and checked again on 2026-12-24 where marked.

## Loader

- `ModManager` loads `plugin_*.dll` from the version folder of a mod, adds every `FortressCraftMod` in it as a component of its own object, and only after all plugins are loaded calls `Register()` on each. `Awake()` therefore runs before any `Register()`. Checked in the decompiled code on 2026-12-24.
- `FortressCraftMod` derives directly from `MonoBehaviour` and declares no Unity message itself (`tests/ShareTests`).
- Seen live with 0.4: registration once per world entry, after the welcome message. The component is disabled in the loading menu, before the main menu.
- Dedicated servers run in batch mode. The mod stays inactive there.

## Camera and HDRP

- In the world `WorldScript.instance.localPlayerInstance.PlayerCamera` equals `Camera.main`. During loading `Camera.main` can be null or old, so both are compared and the game state must be `Playing`.
- Order in one frame: `beginContextRendering`, then for each camera HDRP updates its volume stack, then `beginCameraRendering`, rendering, `endCameraRendering`, at last `endContextRendering`. Values for a camera can be changed only from `beginCameraRendering` on.
- Culling, including the shadow distance, is done before `beginCameraRendering`.
- `HDCamera` sizes volumetric fog history itself. Never enable volumetric fog where the zone has none.
- The HDRP runtime DLL has SHA-256 `C25AAFFCC126FC9D3119E9E24338562A62BFCB4786D135B30CB15CEC0B527E00`. A light record has 224 bytes, with the light type, `minRoughness`, radius and `specularDimmer` at offsets 48, 152, 176 and 200.

## Floor reflection

Read in the decompiled game and HDRP code on 2026-12-25, and in agreement with the owner's log of 0.2.0.

- `UnityBaseManager` renders its floor probe `mRP` only every `FloorInterval` frames: 1, 2 or 3, by the frame time budget of `PGDynamicResolution`. `RoomController` renders the probe of a room every 1, 2 or 4 frames, by its resolution.
- Away from the base the game disables `mRP`. It enables the same object again on return, with its own weight and multiplier.
- `RoomController` writes the weight of its probe in every frame, but not the multiplier.
- HDRP takes the camera of a probe back into a pool after two frames without a capture, and hands out a camera from the pool for the next one. With one probe it is the same camera again; with several this is not certain.

## Menu and input

- The menu clones the `PanelSettings` of the topmost active `UIDocument`, so it uses the game's theme and font, and draws one level above it.
- `PhoenixInput.BeginTextInput(owner)` gives the keyboard to one owner and stops gameplay input. A second menu cannot open meanwhile.
- `PhoenixInput.Bindings` lists the player's key bindings. The menu key is ignored if the player has bound it.
