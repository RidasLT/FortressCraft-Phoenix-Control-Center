# Share Settings format

**Project author: Ridas**

Code: [ShareCode.cs](../../src/settings/ShareCode.cs) (format), [ShareItems.cs](../../src/settings/ShareItems.cs) (list), [Share.cs](../../src/settings/Share.cs) (menu, import, undo). Tests: [Program.cs](../../tests/ShareTests/Program.cs).

## The code

`PCC1-` and Base32 text. Up to 183 characters with all 48 settings, longest accepted text 2048. Spaces and line breaks are ignored.

| Part | Size | Meaning |
| --- | --- | --- |
| Schema | 1 byte | `1` |
| Version | 3 bytes | the mod that made the code. Information only |
| Fingerprint | 4 bytes | of the list of settings: keys, order, ranges. `C48E1FC9` for schema 1 |
| Count | 1 byte | 48 |
| Values | 48 × 16 bits | one step number per setting, or "game's own value" |
| Checksum | 6 bytes | start of the SHA-256 of everything before it |

A code holds settings only: no names, paths, world or hardware data.

## Import

1. The text is checked completely: prefix, characters, length, checksum, schema, fingerprint, every range. One fault refuses the whole code, with a reason.
2. **Preview** lists what would change.
3. **Apply** first writes the current settings to `share-undo.cfg`, then all values. If a file cannot be written, everything goes back. Either all settings change or none.
4. **Undo** brings the former settings back, also after the game was restarted.

A setting that has no effect at the player's location is stored and acts later.

## Compatibility

| Code | Result |
| --- | --- |
| 0.1.0, 0.2.0, 0.2.1 | accepted, the same schema. Real codes of released versions are in [released-codes.txt](../../tests/ShareTests/released-codes.txt) |
| `PUG1-…` of the former combined mod | refused with a reason |
| Phoenix Global Illumination | refused with a reason. Each mod has its own codes |

**A changed list of settings needs a new schema number** and a new `tests/ShareTests/schema-<n>.txt`. The test fails when the list changes without it.

There is no network access. The clipboard is read or written only when the player presses the button.
