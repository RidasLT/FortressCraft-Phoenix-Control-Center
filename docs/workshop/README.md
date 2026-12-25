# Steam Workshop

**Project author: Ridas**

| | |
| --- | --- |
| Item | [3861377380, Phoenix Control Center](https://steamcommunity.com/sharedfiles/filedetails/?id=3861377380) |
| History | the same item held [Advanced Graphics Control Center 0.3.3](../../archive/README.md) until 2026-12-25 |
| Version | 0.2.1 Public Edition, published 2026-12-25 16:49:40 UTC |
| Verified | title, description, visibility, pictures, and the files downloaded through Steam. Loading it in the game as a subscriber: NOT TESTED |

| Document | Content |
| --- | --- |
| [MANIFEST](../../releases/workshop/v0.2.1/MANIFEST.md) | what is published, checksums, verification |
| [PUBLISHING-LT](../../releases/workshop/v0.2.1/PUBLISHING-LT.md) | how to update the item (Lithuanian) |
| [Description](../../releases/workshop/v0.2.1/WORKSHOP_DESCRIPTION-EN.md), [Steam text](../../releases/workshop/v0.2.1/WORKSHOP_DESCRIPTION-STEAM.txt) | the published texts |
| [Pictures](../design/Steam-Workshop/README.md) | the three originals and ideas for more |
| [WorkshopUpdate](../../tools/WorkshopUpdate/) | the tool. It knows only this item |

## Two packages, one DLL

The Workshop needs another manifest than the ZIP. The plugin is byte-identical.

| File | GitHub ZIP | Workshop |
| --- | --- | --- |
| `plugin_InferSSD.PhoenixControlCenter.dll` | `CA35855C54A2B4557D48A3DDB99FF46083E6150A4D3522C817CE5B963192CEFB` | the same |
| `mod.config` | `8F5155CE…0E4B` | `B4EF50DDEA8DE48E57784DF50959C7A6A3C989CAFFF926E21629089F78CE9749` |
| Difference | description of the test version, author line with the technical name | full description, author Ridas, change note, visibility Public, tags |

Mod ID and manifest version are the same, so install only **one** of the two.

## Rules

- Update this item, never create another one. Item 3862933689 is Phoenix Global Illumination and is never touched.
- The cover belongs to the author and is not replaced without a request.
- Every update needs the author's approval. Nothing is published from GitHub Actions.
