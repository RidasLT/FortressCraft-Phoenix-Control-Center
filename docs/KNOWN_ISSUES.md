# Known issues and limits

Evidence labels: **LIVE** (seen in the game), **OFFLINE** (production code run by the tests), **SOURCE** (read in code).

## This version

- 0.2.0 has not run in the game. Its look, frame time, input, menu layout with the game's font and clipboard access are unverified.
- Settings of the older builds (`PhoenixUltraGI` folder) and their `PUG1-…` codes are not read.

## Stored settings waited for the menu · fixed in 0.2.0, OFFLINE

Up to 0.1.0 `activated` in `src/Mod.cs` was set only when the menu opened. The owner's logs of 0.1.0 show it: values were applied only after `menu open`. `tests/HostTests/Host.cs` part 3 and `Stages.cs` part 5 cover the repair. **LIVE** confirmation is open.

## Reflection settings inside rooms · OPEN

**SOURCE**. `RoomController` writes the weight of its floor probe every frame. With Ground reflections OFF this mod sees a foreign write and gives back all held light values: floor, SSR and direct specular. Since 0.2.0 they are applied again three times, then the game keeps them until the camera or world changes. A lasting repair would have to treat each value separately. It needs its own task.

- The floor roughness filter is stored as OFF when the game changes it on a probe. This was so before 0.2.0.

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
