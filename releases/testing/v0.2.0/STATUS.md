# 0.2.0 Public Edition · TESTUOJAMA · žaidime nepatikrinta

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. **Ankstesnė versija:** 0.1.0.

## PASS OFFLINE

| Patikra | Rezultatas |
| --- | --- |
| DLL surinkimas | 0 įspėjimų, 0 klaidų |
| Dešimt šviesų ir nustatymų rinkinių | be klaidų |
| Paleidimas be meniu, vėluojantys ištekliai, Mod Enabled, pasaulio keitimas, vaikščiojimas, Alt+Tab | 96, be klaidų |
| Visi grafikos nustatymai palyginti su 0.3.17 | 890 kadrų, 0 skirtumų |
| Share Settings, 0.1.0 kodai, meniu sudėtis, viešo DLL auditas | 79, be klaidų |
| Kartu su Phoenix Global Illumination 0.1.5 ekspozicijos kodu | 9, be klaidų. 60 nustatymų rinkinių, abi įkėlimo tvarkos |
| Meniu tekstų pločiai | 367, be klaidų (Arial ir Segoe UI, žaidimo šriftas gali skirtis) |
| Darbas uždarius meniu (`LateUpdate`, modeliuota) | 0 baitų per kadrą, 0 objektų paieškų, 0 žurnalo eilučių |

Tai modeliuoti bandymai. Vaizdas, sparta, tikra įvestis ir meniu išvaizda žaidime: **NOT TESTED**.

## 🟡 Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixControlCenter\1`. Nustatymai laikomi kitur ir liks.
3. Išskleiskite ZIP į `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\`.
4. „Advanced Graphics Control Center“ (`InferSSD.PhoenixReflections`) turi būti išjungtas.

**Grįžimas:** tuo pačiu būdu įdiekite `releases/testing/v0.1.0`.

## 🟡 Bandymas žaidime

Prieš pradėdami turėkite bent vieną gerai matomą išsaugotą nustatymą, pvz., Saturation −100, ir vieną iš Reflections.

| Nr. | Veiksmas | Turi būti |
| ---: | --- | --- |
| 1 | Įkelkite pasaulį ir **nespauskite NUM /** | |
| 2 | Pažiūrėkite į vaizdą | Išsaugoti nustatymai jau veikia, taip pat ir atspindžių |
| 3 | NUM / | Atsidaro meniu, viršuje „0.2.0 Public Edition“ |
| 4 | Dešinysis pelės klavišas, tada eikite | Meniu matomas, žaidėjas eina ir dairosi, paspaudimai nieko nestato ir nekasa |
| 5 | Vėl dešinysis klavišas | Kamera sustoja, žymeklis grįžta į meniu |
| 6 | Pakeiskite po vieną nustatymą keliose kategorijose | Vaizdas keičiasi, rodyklė grąžina žaidimo reikšmę |
| 7 | Lighting nuslinkite žemyn, pereikite į Colors ir grįžkite | Slinkties vieta išliko |
| 8–9 | Uždarykite ir atidarykite meniu | Ta pati kategorija ir vieta |
| 10 | Alt+Tab į kitą programą, palaukite, grįžkite ir uždarykite pauzę | Meniu grįžta, pauzės langas veikia įprastai |
| 11 | Mod Enabled OFF, tada ON | OFF: žaidimo vaizdas. ON: jūsų nustatymai |
| 12 | Peržiūrėkite kategorijas | Diagnostics nėra |
| 13 | Perkraukite žaidimą, tada įkelkite ir kitą pasaulį | Nustatymai veikia be meniu, kategorija ta pati |
| 14 | Įjunkite ir Phoenix Global Illumination 0.1.5 | NUM / ir NUM * atidaro savo meniu, Restore Game Defaults viename nekeičia kito, Exposure comp. su Eye Adaptation tamsoje nemirga |

Jei kas nors nepavyksta, nurodykite žingsnio numerį. Žurnalas: `%USERPROFILE%\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\Player.log`.

## Žinomos ribos

- Ground reflections ir kiti atspindžių nustatymai patalpose (kambarių valdikliuose) gali grįžti į žaidimo reikšmes: žaidimas ten kas kadrą rašo zondo stiprumą. Po trijų bandymų modas nusileidžia iki kito kameros ar pasaulio pakeitimo.
- Eilutė matoma tik tada, kai žaidimas tą efektą naudoja. Kai modas OFF, šviesų eilutės rodomos visada, bet užrakintos.
- Kol vaikščiojate su vienu meniu, kito modo meniu atidarymas jį uždaro arba paslepia.
- Po žaidimo atnaujinimo, kuris pakeis HDRP biblioteką, taškinių ir prožektorių šviesų slankikliai bus paslėpti, kol jie bus patikrinti iš naujo.
