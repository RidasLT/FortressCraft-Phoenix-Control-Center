# Project status

**2026-12-25 · 0.2.1 Public Edition is stable. It is published in Workshop item 3861377380 and verified.** Project author: Ridas.

| Item | State |
| --- | --- |
| Package | `releases/stable/v0.2.1/Phoenix-Control-Center-0.2.1-Public.zip`, SHA-256 `0BD6212AD79E08B2043604956FB25F5C02F4FDBFA43436EEFB6F5D917E0AE296` |
| Changes since 0.2.0 | Reflections: no flicker, rows always there, stored values kept and applied again. Nothing else |
| Offline tests | PASS OFFLINE, 0 failures, with GI 0.1.5: `logs/2026-12-25-hotfix/tests/SUMMARY.txt` |
| Live test | 0.2.1: PASS LIVE for the Reflections repair, by the owner. 0.2.0: FAIL LIVE (Reflections flicker), start without the menu seen working in the owner's log |
| Backups with sources | 0.2.0: `backups/2026-12-25-v0.2.0-before-hotfix/`. 0.1.0: `backups/2026-12-25-v0.1.0-before-public/` |
| Workshop | Item 3861377380, https://steamcommunity.com/sharedfiles/filedetails/?id=3861377380. State and checksums: `releases/workshop/v0.2.1/MANIFEST.md`. Backup of the old item: `backups/2026-12-25-workshop-3861377380-before/` |
| Stable version | 0.2.1 |
| GitHub | Private: https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center. Branch `main`, tags `v0.1.0`, `v0.2.0`, `v0.2.1`, `legacy-0.3.3`, one Release for each. Verified on 2026-12-25: private, clone identical to the local files, DLLs reproducible, Release files identical to the local ZIPs, Actions run passed. No Projects board: the login has no right for it |
| Only on the author's PC | `logs/`, `backups/`, `build/`, the original of the menu concept, the older project with 0.1.0–0.3.2 and 0.3.4–0.3.17. GitHub is not a complete backup |

## Open

The same items are [Issues](https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center/issues).

| Item | Kind | Note |
| --- | --- | --- |
| Load the Workshop version in the game as a subscriber | owner | Not tested. The local copy in `Mods` has the same mod ID, so remove it for that test |
| Full live test together with Phoenix Global Illumination 0.1.5 | owner | Not reported |
| Ground reflections OFF does not last inside rooms | known defect, older than this project, other cause than the flicker | [KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md). Needs its own task |
| The GI menu comes back when the player starts to walk in this menu | finding for the GI project | [KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md). GI was not changed |
| GPU cost of single effects | not measured | Needs the game |
| Genuine pictures of Spot Lights, Point Lights, Surface Lighting, Colors, Lighting, Atmosphere and Post Processing | owner | [Plan](docs/design/Steam-Workshop/README.md) |
