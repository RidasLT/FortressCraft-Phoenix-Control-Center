# Project status

**2026-12-25 · The hotfix 0.2.1 Public Edition is packaged for testing. It has not run in the game and is not stable. 0.2.0 failed its live test.** Project author: Ridas.

| Item | State |
| --- | --- |
| Package | `releases/testing/v0.2.1/Phoenix-Control-Center-0.2.1-Public.zip`, SHA-256 `0BD6212AD79E08B2043604956FB25F5C02F4FDBFA43436EEFB6F5D917E0AE296` |
| Changes since 0.2.0 | Reflections: no flicker, rows always there, stored values kept and applied again. Nothing else |
| Offline tests | PASS OFFLINE, 0 failures, with GI 0.1.5: `logs/2026-12-25-hotfix/tests/SUMMARY.txt` |
| Live test | 0.2.1: NOT TESTED, 14 steps in `releases/testing/v0.2.1/STATUS.md`. 0.2.0: FAIL LIVE (Reflections flicker), start without the menu seen working in the owner's log |
| Backups with sources | 0.2.0: `backups/2026-12-25-v0.2.0-before-hotfix/`. 0.1.0: `backups/2026-12-25-v0.1.0-before-public/` |
| Workshop | Texts and instructions in `releases/workshop/v0.2.1/`. Not uploaded. Cover and screenshots BLOCKED |
| Stable version | None |

## Open

| Item | Kind | Note |
| --- | --- | --- |
| Live test of 0.2.1, alone and with Phoenix Global Illumination 0.1.5 | owner | Before anything else |
| Approval of the Workshop description | owner | `releases/workshop/v0.2.1/WORKSHOP_DESCRIPTION-EN.md` |
| Cover and genuine screenshots | owner | `docs/design/Steam-Workshop/README.md` |
| Ground reflections OFF does not last inside rooms | known defect, older than this project, other cause than the flicker | [KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md). Needs its own task |
| The GI menu comes back when the player starts to walk in this menu | finding for the GI project | [KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md). GI was not changed |
| Workshop item "Advanced Graphics Control Center" has the same controls | owner decision | Not changed. It must be off while this mod is used |
| GPU cost of single effects | not measured | Needs the game |
