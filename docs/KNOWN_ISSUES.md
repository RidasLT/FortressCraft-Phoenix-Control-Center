# Known issues and limits

Evidence labels: **LIVE** (seen in the game), **OFFLINE** (production code run by the tests), **SOURCE** (read in code).

## This version

- 0.1.0 has not run in the game. Its look, frame time, menu layout with the game's font and clipboard access are unverified.
- Settings of the older builds (`PhoenixUltraGI` folder) and their `PUG1-…` codes are not read.

## Stored settings wait for the menu · OPEN, not fixed in 0.1.0

**OFFLINE + SOURCE**, known since 0.3.13. The settings files are read at start, but nothing is applied until the menu is opened once. Leaving the world resets this, so the menu has to be opened again after each world load.

- Cause: `activated` in `src/Mod.cs` is set only when the menu opens, and is cleared whenever the game state is not `Playing`.
- Confirmed by `tests/HostTests/Host.cs`, part 3: 120 frames in the world with stored settings, no change. After NumPad / all of them act.
- Workaround: press NumPad / twice after loading a world.
- Likely repair: set `activated` and call `section.Begin()` once the camera gate passes, if a stored setting differs from the default. It needs its own task and a live test, because it changes what happens during world loading.
- Phoenix Global Illumination has the same behaviour for Eye Adaptation and Natural Vision.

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
