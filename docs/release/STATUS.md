# 0.2.1 Public Edition · STABILI · savininko patvirtinta

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. **Projekto autorius:** Ridas. **Ankstesnė versija:** 0.2.0, FAIL LIVE (mirganti Reflections kategorija).

## PASS LIVE

Ridas 2026-12-25 žaidime sėkmingai išbandė pataisytą Reflections meniu ir patvirtino šį paketą publikuoti. Atskiri 14 žingsnių rezultatai nepateikti, todėl kitos dalys toliau remiasi modeliuotais bandymais.

## PASS OFFLINE

| Patikra | Rezultatas |
| --- | --- |
| DLL surinkimas | 0 įspėjimų, 0 klaidų |
| **Naujas:** tikras meniu langas, pelė ir imituotas žaidimo grindų zondas | 67, be klaidų. Pirmosios dvi dalys su 0.2.0 kodu: 10 klaidų iš 21 |
| Dešimt šviesų ir nustatymų rinkinių | be klaidų |
| Paleidimas be meniu, Mod Enabled, pasaulio keitimas, vaikščiojimas, Alt+Tab | 96, be klaidų |
| Visi grafikos nustatymai palyginti su 0.3.17 | 890 kadrų, 0 skirtumų |
| Share Settings, 0.1.0 kodai, viešo DLL auditas | 79, be klaidų |
| Kartu su Phoenix Global Illumination 0.1.5 ekspozicijos kodu | 9, be klaidų |
| Meniu tekstų pločiai | 392, be klaidų (Arial ir Segoe UI, žaidimo šriftas gali skirtis) |

Tai modeliuoti bandymai. Žaidime neišbandyta arba nepatvirtinta: efektų kaina vaizdo plokštei, kita aparatūra, visas suderinamumas su Phoenix Global Illumination.

## 🟡 Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixControlCenter\1`. Nustatymai laikomi kitur ir liks.
3. Išskleiskite `Phoenix-Control-Center-0.2.1-Public.zip` į `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\`.
4. „Advanced Graphics Control Center“ (`InferSSD.PhoenixReflections`) turi būti išjungtas.

**Grįžimas:** pakartokite 1–3 žingsnius su `releases/testing/v0.2.0` arba `v0.1.0` ZIP. Nustatymų failai ir Share Settings kodai visose trijose versijose tie patys.

## Bandymo žaidime sąrašas

| Nr. | Veiksmas | Turi būti |
| ---: | --- | --- |
| 1 | Paleiskite žaidimą ir įkelkite pasaulį | |
| 2 | Nespauskite NUM /, pažiūrėkite į vaizdą | Išsaugoti nustatymai jau veikia |
| 3 | NUM / | Atsidaro meniu, viršuje „0.2.1 Public Edition“ |
| 4 | Pasirinkite Reflections | Matomos penkios eilutės |
| 5 | Stebėkite bent 20 sekundžių, pasidairykite | Niekas nemirga |
| 6 | Perjunkite Ground reflections kelis kartus | Suveikia kiekvienas paspaudimas |
| 7 | Tempkite Floor intensity | Slankiklis nenutrūksta |
| 8 | Tempkite Capture specular | Slankiklis nenutrūksta |
| 9 | Dešinysis pelės klavišas, tolkite nuo bazės su atidarytu meniu | |
| 10 | Stebėkite Reflections | Ground reflections, Floor intensity ir Capture specular lieka vietoje. Apačioje paaiškinta, kodėl jos ten neveikia |
| 11 | Grįžkite prie bazės, įeikite į kambarį | |
| 12 | Stebėkite Reflections | Niekas nemirga, jūsų reikšmės tos pačios ir vėl veikia |
| 13 | Uždarykite ir atidarykite meniu | Ta pati kategorija, tos pačios reikšmės |
| 14 | Peržiūrėkite kitas kategorijas | Veikia kaip anksčiau |

Jei kas nors nepavyksta, nurodykite žingsnio numerį. Žurnalas: `%USERPROFILE%\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\Player.log`.

## Žinomos ribos

- **Ground reflections OFF kambaryje** gali negalioti: žaidimas ten kas kadrą rašo zondo stiprumą. Modas pabando tris kartus ir nusileidžia. Meniu tada rašo „The game holds this value“, išsaugota reikšmė lieka ir vėl taikoma prie kitų grindų. Tai atskiras, dar neišspręstas defektas.
- Screen space reflections eilutė užrakinta („Off in the game“), kol šis efektas išjungtas pačiame žaidime.
- Kitose kategorijose eilutė matoma tik tada, kai žaidimas tą efektą naudoja.
- Kol vaikščiojate su vienu meniu, kito modo meniu atidarymas jį uždaro arba paslepia. Suderinamumas su Phoenix Global Illumination žaidime iki galo nepatikrintas.
- Po žaidimo atnaujinimo, kuris pakeis HDRP biblioteką, taškinių ir prožektorių šviesų slankikliai bus paslėpti, o Capture specular neveiks, kol jie bus patikrinti iš naujo.
