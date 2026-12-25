# Workshop release 0.2.1 Public Edition

**State: PUBLISHED on 2026-12-25, 16:49:40 UTC, and verified.** Ridas approved the changed mod ID and the update.

| Field | Before | Now |
| --- | --- | --- |
| Item | 3861377380, https://steamcommunity.com/sharedfiles/filedetails/?id=3861377380 | the same |
| Title | Advanced Graphics Control Center | Phoenix Control Center |
| Mod ID inside | `InferSSD.PhoenixReflections` | `InferSSD.PhoenixControlCenter` |
| Project author | not named | Ridas |
| Content | 0.3.3, 98076 bytes | 0.2.1 Public Edition, 132877 bytes |
| Visibility, tags | Public; Graphics, Interface | unchanged |
| Cover | 742396 bytes, SHA-256 `F5E70C38D64B672A62C6CDA4CC940A4DBAB8315306F70CC75C9F1D44F193E3BA` | unchanged, never sent |
| Gallery | two menu pictures of 0.3.3, two pictures of the base | `01-…Showcase.jpg`, `02-Reflections-Settings.png`, `03-Share-Settings.png` |

## Content

| File | SHA-256 | Origin |
| --- | --- | --- |
| `plugin_InferSSD.PhoenixControlCenter.dll` | `CA35855C54A2B4557D48A3DDB99FF46083E6150A4D3522C817CE5B963192CEFB` | unchanged from the approved ZIP `0BD6212A…E296` |
| `mod.config` | `B4EF50DDEA8DE48E57784DF50959C7A6A3C989CAFFF926E21629089F78CE9749` | this folder. Differs from the ZIP (`8F5155CE…0E4B`) in description, change note, visibility (Public) and tags (Graphics, Interface). Mod ID and version are the same |

## Verification after the update

| Check | Result |
| --- | --- |
| Steam's answers | `k_EResultOK` for the update, the three pictures and the removals |
| Item | the same number and creation date; no new item; 17 subscribers as before, no comments or votes before and after |
| Title, description | identical to this folder, in the public Web API and on the public page |
| Visibility | Public |
| Downloaded content | fetched through Steam like a subscriber: exactly `mod.config` and the plugin, both SHA-256 as above. Nothing of `InferSSD.PhoenixReflections` 0.3.3 is left |
| Cover, gallery | the downloaded pictures have the SHA-256 of the originals, order 01, 02, 03 |
| Phoenix Global Illumination 3862933689, Quest Assistant 3860583670 | unchanged |
| Loading in the game as a subscriber | NOT TESTED |

All four old pictures had been removed, and both menu screenshots added, on the page before the update was sent, not by the tool. The update therefore made them double for a few minutes; the first pair was removed. The tool's only FAIL (`tags unchanged`) came from another order of the same two tags; the comparison was corrected. Logs: `logs/2026-12-25-workshop/`.

## Description

The owner's text of 2026-12-25 as Steam BBCode. Added after checking it against the code: a link to Phoenix Global Illumination (3862933689, same owner), and two lines for subscribers of the old mod: settings are not carried over, a manually installed old copy must be removed.

The hardware and the game version agree with the owner's computer and the project records.
