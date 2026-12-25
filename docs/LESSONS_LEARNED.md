# Lessons learned

**Project author: Ridas**

What did not work, what was found instead, and where the evidence is. Read this before trying one of these ideas again.

## Defects of released versions

| What went wrong | Why | Now |
| --- | --- | --- |
| Stored settings waited for the menu (0.1.0) | The flag that lets the mod act was set only when the menu opened | `Tick` starts as soon as the player and the camera exist. [ARCHITECTURE](ARCHITECTURE.md), "Start" |
| The Reflections page flickered (0.2.0) | "No capture for two frames" was taken as "the floor is gone". The game renders the floor every 1 to 4 frames | 30 frames of patience in `CaptureTrack`, and rows never depend on a resource. [KNOWN_ISSUES](KNOWN_ISSUES.md) |
| Clicks were lost, sliders let go (0.2.0) | The page was rebuilt whenever a row came or went, also during a click | The window makes its rows once per category |
| 0.2.0 passed every offline test and failed in the game | The tests called the backends, not the real window, and the simulated floor was rendered in every frame | `tests/MenuTests` runs the real window with captures every 1 to 4 frames, in a room and away from the base |
| Spot highlight sliders stopped working after a rewrite (up to 0.3.2) | Strength was applied before the eligibility and the minimum roughness of the lamp | Order restored in 0.3.3. [Report](research/CC_0_3_3_SPOT_REPAIR.md) |

**A passed simulation is not a passed game.** Since 0.2.0 only the author's test in the game makes a version stable.

## Approaches that were rejected

| Idea | Result |
| --- | --- |
| Write camera values in `beginContextRendering` | No effect. HDRP rebuilds the volume stack of each camera afterwards |
| Hook the camera in `Register()` | Then Exposure comp. can come after Eye Adaptation of the other mod: up to 4 EV wrong in dark places. The hook stays in `Awake()` |
| Hold a value against the game without a limit | Two writers in every frame. `Retry` tries three times and then yields |
| Remove white points in the floor with highlight softness | They are part of the probe's own image. Only Floor intensity, Capture specular and the roughness filter reach them |
| Change the strength of highlights with a normal light setting | HDRP 17.2 has only on and off per light. That is why the private copy of the light buffer exists |
| A general shadow distance | HDRP reads it before the camera callback |
| Switch volumetric fog or SSR on where the game does not use them | Not possible from the camera callback. Both can only be switched off |
| Vignette, lens distortion, motion blur, micro shadows, color filter, shadow, midtone and highlight colors | Removed by the author in [0.3.1](research/CC_0_3_1_SHADOWS_AND_MARKERS.md) and [0.3.2](research/CC_0_3_2_FOG_DENSITY.md). Do not bring them back without a request |
| A Diagnostics page for players | Removed in 0.2.0. Kept as history at tag `v0.1.0` and in the [archive](../archive/README.md) |

## Performance considerations

The cost of single effects was **never measured**. From the code only this is known:

- With no stored setting the mod does nothing until the menu opens. Values that are not changed write nothing.
- The private light buffer copy is made only while a point, spot or capture setting is used.
- The mod renders no extra camera and no extra image. The game's floor reflection is a second view of the scene; Ground reflections OFF takes its weight away, and whether the game then saves the time was not measured.
- The frame time in the menu is the whole GPU frame. It does not show the cost of one setting.

## Working method

- Prove a defect with a failing test or the author's log before repairing it. Both are kept in `logs/` on the author's PC.
- Never lower a test to make it pass. The recorded behaviour of 0.3.17 is the reference.
- Most sources use CRLF. `sed` of Git Bash strips it, so files are edited as bytes.
- Git compares size and time before content. Two snapshots with the same size and time were nearly mixed up when the history was imported. Every imported file was therefore compared with its backup.
