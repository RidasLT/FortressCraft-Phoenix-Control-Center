# Kaip publikuoti Steam Workshop

**Būsena 2026-12-25: neįkelta ir dar negalima kelti.** Trūksta trijų dalykų:

1. Jūsų bandymo žaidime su šiuo paketu (`releases\testing\v0.2.1\STATUS.md`) ir patvirtinimo.
2. Patvirtinto aprašymo (`WORKSHOP_DESCRIPTION-EN.md`).
3. Patvirtinto viršelio ir tikrų ekrano nuotraukų (`docs\design\Steam-Workshop\README.md`).

Eiga ta pati, kuria 2026-12-25 įkeltas Phoenix Global Illumination. `Mods` yra `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods`, **modo aplankas** yra `Mods\InferSSD.PhoenixControlCenter`.

## 1. Paruoškite aplanką (žaidimas uždarytas)

1. Aplanke `1` turi būti tik `mod.config` ir `plugin_InferSSD.PhoenixControlCenter.dll` iš patvirtinto ZIP. Žaidimas kelia visą aplanką `1`.
2. `SteamPreview.png` padėkite **šalia** aplanko `1`, ne jame.
3. Aplanke `Mods` turi būti `MyAuthorIds.txt` su eilute `InferSSD`. Jis jau yra.
4. Modo aplanke **neturi būti** `WorkshopFileId.config`. Tai būtų kito puslapio numeris. Niekada jo nekopijuokite iš kito modo: būtų perrašytas Phoenix Global Illumination (3862933689) arba senasis „Advanced Graphics Control Center“.

## 2. Įkelkite kaip privatų

1. Per pasaulio pasirinkimo langą atidarykite modų valdymą ir „Phoenix Control Center“ eilutėje paspauskite Workshop mygtuką.
2. Lange turi būti **NAUJĄ MODĄ** (NEW MOD) ir **InferSSD.PhoenixControlCenter**. Jei rašo ATNAUJINTI (UPDATE) arba kitą vardą, spauskite **Atšaukti**.
3. Žaidimas pats įkelia pavadinimą, aprašymą, žymas Graphics ir Lighting bei viršelį. Puslapis bus **privatus**.

## 3. Patikrinkite ir publikuokite

1. Steam puslapyje peržiūrėkite tekstą ir viršelį, pridėkite galeriją.
2. Naują `WorkshopFileId.config` nukopijuokite į šį aplanką: jo reikės kiekvienam atnaujinimui.
3. Kai viskas tinka, pakeiskite matomumą į **Public**.

Kiekvienas įkėlimas iš naujo nustato matomumą, aprašymą ir žymas pagal `mod.config`. Kad atnaujinimas nepaslėptų viešo puslapio, naujos versijos `<Visability>` turės būti `Public`.
