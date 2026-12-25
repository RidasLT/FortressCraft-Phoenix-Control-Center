# Phoenix Control Center 0.1.0 · ataskaita

2026-12-24. Grafikos valdikliai iš bendros versijos 0.3.17 iškelti į savarankišką projektą. Paketas paruoštas bandymui, bet **žaidime dar nepaleistas** ir nelaikomas stabiliu.

## Kas liko

| Kategorija | Turinys |
| --- | --- |
| Reflections | Ground reflections, Floor intensity, Screen space reflections, Floor roughness filter, Capture specular |
| Spot Lights | Spotlight specular, lygis, blyksnio minkštumas |
| Point Lights | Point specular, minkštumas |
| Surface Lighting | Direct specular |
| Colors | Saturation, Contrast, Temperature, Tint, Hue shift |
| Lighting | Exposure comp., Indirect diffuse, AO, saulės stiprumas, spalva, šešėliai ir jų minkštumas, Contact shadows |
| Atmosphere | Fog density, Volumetric fog, Fog color, Sky fog tint |
| Post Processing | Bloom, Film grain, Chromatic aberration, Depth of field, Tonemapping |
| Bendra | Išsaugojimas, atskiri atstatymo mygtukai, numatytosios reikšmės žymeklis, Restore Game Defaults (tik šio modo 48 nustatymai), Share Settings su peržiūra ir Undo, šešių eilučių Diagnostics puslapis, NUM / |

## Kas pašalinta

GI variklis, šešėliuokliai, GI View, Eye Adaptation, Natural Vision, Live Tuning, jų diagnostika ir testai. DLL nebeturi šešėliuoklių rinkinio ir nebenaudoja `AssetBundleModule` bei `ScreenCaptureModule`.

## Dydis

| | 0.3.17 | 0.1.0 |
| --- | ---: | ---: |
| Modo C# failai | 45 | 22 |
| Modo C# eilutės | 6943 | 2620 |
| Modo C# dydis | 395 KB | 136 KB |
| DLL | 286 720 B | 113 664 B |
| Viso projekto C# failai ir eilutės* | 999 / 182 959 | 43 / 4362 |
| Visas projektas* | 2543 failai, 34,1 MiB | 83 failai, 2,5 MiB |

\* Abiem projektams neskaičiuojami `build`, `bin`, `obj`, `logs`, `releases`, `backups`, `archive`, `Library` ir `Temp` aplankai. Visas senas projektas be Unity talpyklų: 8712 failų, 207,2 MiB.

Iš 82 failų 8 identiški originalui, 9 pakeisti tik vardai, 40 pritaikyta, 25 nauji. Kiekvieno failo kilmė ir SHA-256 yra `EXTRACTION_MANIFEST.csv`.

## Suderinamumas su Phoenix Global Illumination

1. Nė vienos HDRP savybės nerašo abu modai. Tikrinta pagal kodą ir paleidus abiejų modų kodą kartu.
2. **Rastas ir šiame mode išspręstas vienas konfliktas.** Eye Adaptation skaito Exposure comp. Jei šis modas ją įrašytų vėliau, tamsa būtų neteisingo šviesumo (bandyme iki 4 EV). Dabar šio modo funkcija prijungiama anksčiau nei kitų modų, bet kuria įkėlimo tvarka. Su 60 nustatymų rinkinių rezultatas sutampa su 0.3.17.
3. Saturation ir Natural Vision naudoja skirtingus HDRP komponentus. HDRP juos sujungia taip pat kaip 0.3.17.
4. GI projektas nekeistas. Jo dokumentuose siūlomas `beginContextRendering` šiam tikslui netinka, nes HDRP po jo reikšmes perskaičiuoja.

## Ką svarbu žinoti

1. **Prieš bandymą išjunkite `InferSSD.PhoenixReflections`**, taip pat Workshop 0.3.3 „Advanced Graphics Control Center“. Kitaip tie patys efektai veiks dvigubai. Workshop įrašas nekeistas.
2. **Žinomas defektas, tyčia netaisytas:** išsaugoti nustatymai pradeda veikti tik atidarius meniu po kiekvieno pasaulio įkėlimo. Testas tai patvirtina. Priežastis ir siūlomas taisymas yra `docs/KNOWN_ISSUES.md`. Tą patį elgesį turi ir GI modo Eye Adaptation.
3. 0.3.17 turėjo devintą kortelę „Shadows“, kurios jūsų aštuonių kategorijų sąraše nėra. Kad valdikliai nedingtų, jos penkios eilutės perkeltos į Lighting pabaigą.
4. Seni nustatymai ir `PUG1-…` kodai neperkeliami.
5. Antrašte „GLOBAL PROJECT MAINTENANCE“ pavadinto dokumento neradau. Taisyklės `AGENTS.md` surinktos iš esamų projektų `AGENTS.md` failų ir bendrų agento taisyklių. Peržiūrėkite, ar nieko netrūksta.

Diegimas, bandymo žingsniai ir žinomos ribos yra `STATUS.md`, patikros `REGRESSION.md`.
