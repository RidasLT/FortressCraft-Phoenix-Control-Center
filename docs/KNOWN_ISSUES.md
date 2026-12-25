# Known issues and limits

**Project author: Ridas**

Evidence labels: **LIVE** (seen in the game), **OFFLINE** (production code run by the tests), **SOURCE** (read in code).

## This version

- **LIVE** · The owner tested the corrected Reflections menu of 0.2.1 and approved it. Frame time, other hardware and full use together with Phoenix Global Illumination are unverified.
- **LIVE** · With the game's font the window title touches the version number (owner's screenshots of 0.2.1). Cosmetic, not changed.
- **SOURCE** · Workshop item 3861377380 held `InferSSD.PhoenixReflections` 0.3.3. The game activates and trusts Workshop mods by item number, so subscribers stay subscribed and enabled when the mod ID inside changes. It skips a second mod only if the mod ID is the same: a manually installed `InferSSD.PhoenixReflections` would therefore run beside this mod.
- Settings of the older builds (`PhoenixUltraGI` folder) and their `PUG1-…` codes are not read.

## Stored settings waited for the menu · fixed in 0.2.0, OFFLINE

Up to 0.1.0 `activated` in `src/Mod.cs` was set only when the menu opened. The owner's logs of 0.1.0 show it: values were applied only after `menu open`. `tests/HostTests/Host.cs` part 3 and `Stages.cs` part 5 cover the repair. **LIVE**: the owner's log of 0.2.0 shows the values applied before the first `menu open`.

## The Reflections category flickered and went empty · fixed in 0.2.1, OFFLINE

**LIVE** in 0.2.0, reported by the owner. The game renders the floor probe every 1 to 4 frames ([ENGINE_FACTS.md](research/ENGINE_FACTS.md)). `Capture.cs` took a probe without a capture for more than two frames as gone, so at an interval of 3 the Capture specular row was hidden and shown again many times a second. Each change also dropped the click of that frame and ended a drag, and Capture specular was not applied at all. Away from the base the game disables the probe, and every row depended on it. `CaptureTrack` now allows 30 frames, and the rows no longer depend on resources. `tests/MenuTests` reproduces it with the 0.2.0 sources (`logs/2026-12-25-hotfix/red-0.2.0.txt`). **LIVE**: confirmed by the owner on 2026-12-25.

## Reflection settings inside rooms · OPEN

**SOURCE**. `RoomController` writes the weight of its floor probe every frame. With Ground reflections OFF this mod sees a foreign write and gives back all held light values: floor, SSR and direct specular. Since 0.2.0 they are applied again three times, then the game keeps them until another floor probe comes into use (0.2.1) or the camera or world changes. The menu says so and keeps the stored values. This has another cause than the flicker of 0.2.0 and was left as it is. A lasting repair would have to treat each value separately. It needs its own task.

## Two menus in one game

- **SOURCE** · Phoenix Global Illumination 0.1.5 sets its menu aside when another menu takes the input, and shows it again as soon as the input is free. If its menu was open and the player starts to walk in this menu, the GI menu comes back and this one closes. Nothing is lost. A change would belong to the GI project.

## Limits of the controls

- **SOURCE** · Sun settings change the sun while the player camera renders. Reflection probes rendered in the same time can see them.
- **SOURCE** · Fog density 0 % turns off all fog of the camera. Volumetric fog can only be switched off, never on where a zone does not use it.
- **SOURCE** · Sun softness needs soft sun shadows with high filtering quality. Contact shadow rows appear only where HDRP assigned contact shadows to a light.
- **SOURCE** · There is no general shadow distance: HDRP reads it before the camera callback.
- **SOURCE** · HDRP 17.2 has no continuous specular setting per light. That is why the private light buffer copy exists.
- **OFFLINE** · Highlight softness is a minimum roughness, not a strength. At 0 % specular level it has no visible effect.
- White points inside a floor reflection come from the probe's own image. Only Floor intensity, Capture specular and the roughness filter act on them.
- A value that another mod writes during the same frame wins, and that row is suspended until the mod is loaded again (next world entry).

## Not established

- **LIVE**, 0.2.2 · The owner confirmed Spotlight highlight softness. The live effect of the 0.3.3 repair, of Point softness and of Capture specular is recorded only in CPU logs.
- The cost of single effects was never measured. The menu shows the time of the whole GPU frame, where the game provides it.
