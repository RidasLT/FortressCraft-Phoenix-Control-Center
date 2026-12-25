# Security

**Project author: Ridas**

| Version | Supported |
| --- | --- |
| 0.2.1 Public Edition | yes |
| older, also `InferSSD.PhoenixReflections` 0.3.x | no |

Report a problem to Ridas in a private Issue of this repository. Do not write passwords, tokens or a full `Player.log` into it: the log can contain personal paths and account data.

## What the mod does

- It is loaded by the game's own mod loader. The game asks for confirmation, because a plugin is code.
- It has no network access, starts no programs and does not change game files or worlds.
- It writes its settings only to `%USERPROFILE%\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\PhoenixControlCenter`.
- Share Settings reads and writes the clipboard only when the player presses the button. Codes are checked strictly and contain settings only: [SHARE_SETTINGS](docs/technical/SHARE_SETTINGS.md).
- There is no Diagnostics page, Live Tuning, command file or agent interface. `tests/ShareTests/Public.cs` checks the built DLL.

`tools/WorkshopUpdate` is not part of the mod. It talks to the Steam client that is already signed in, stores no login, and can change only Workshop item 3861377380.

## Check a download

`Get-FileHash <file>.zip -Algorithm SHA256`, then compare with `SHA256SUMS.txt` of the same Release.
