# Kaip atnaujinti Steam Workshop puslapį

**Puslapis:** 3861377380, https://steamcommunity.com/sharedfiles/filedetails/?id=3861377380. Naujo puslapio nekurkite. Būsena yra `MANIFEST.md`.

Įrankis `tools/WorkshopUpdate` naudoja prisijungusią Steam programą ir tas pačias Steam funkcijas kaip žaidimas. Žaidimo paleisti nereikia. Jis pažįsta tik šį puslapį, patikrina savininką ir niekada nekeičia viršelio, žymų ar matomumo. Leisti tik savininkui paprašius.

## Eiga

1. Aplanke `build/workshop/content` turi būti tik `mod.config` iš šio aplanko ir DLL iš stabilaus ZIP. Patikrinkite SHA-256 pagal `MANIFEST.md`.
2. `dotnet build tools/WorkshopUpdate -c Release`
3. Aplanke `build/bin/WorkshopUpdate`:
   - `WorkshopUpdate check` parodo puslapį ir nieko nekeičia;
   - `WorkshopUpdate plan ../../workshop/content ../../../docs/design/Steam-Workshop` parodo, kas būtų siunčiama;
   - `WorkshopUpdate publish ../../workshop/content ../../../docs/design/Steam-Workshop` atnaujina ir patikrina. Nutrūkus galima kartoti.
4. `WorkshopUpdate fetch <naujas aplankas>` atsiunčia viešą turinį palyginimui, `WorkshopUpdate unique` pašalina pasikartojančius paveikslus.
5. Rezultatą įrašykite į `MANIFEST.md` ir `PROJECT_STATUS.md`.

## Per žaidimą (atsarginis būdas)

1. Į `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixControlCenter` nukopijuokite šio aplanko `WorkshopFileId.config`, o į jos aplanką `1` – šio aplanko `mod.config`. `SteamPreview.png` **nedėkite**: tada viršelis lieka.
2. Modų valdyme „Phoenix Control Center“ eilutėje paspauskite Workshop mygtuką. Lange turi būti **ATNAUJINTI** (UPDATE). Jei rašo NAUJĄ MODĄ, spauskite Atšaukti.
3. Galeriją pakeiskite Steam puslapyje.

## Grįžimas

Senasis turinys, tekstas ir paveikslai yra `backups/2026-12-25-workshop-3861377380-before/`.
