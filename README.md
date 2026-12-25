# 🔶 FortressCraft Phoenix — Control Center

<p align="center">
  <img src="docs/images/artwork/workshop-cover.jpg" alt="Patvirtintas Workshop viršelis (reklaminis paveikslas)" width="560">
  <br><sub>Workshop viršelis: reklaminis paveikslas su ankstesniu modo pavadinimu</sub>
</p>

<p align="center">
  <a href="https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center/releases/tag/v0.2.1"><img src="https://img.shields.io/badge/stabili-0.2.1_Public_Edition-2ea043" alt="Stabili versija 0.2.1 Public Edition"></a>
  <img src="https://img.shields.io/badge/žaidimas-1.00d_Early_Access-f97316" alt="Žaidimo versija 1.00d Early Access">
  <img src="https://img.shields.io/badge/Unity-6000.2.7f2-444" alt="Unity 6000.2.7f2">
  <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3861377380"><img src="https://img.shields.io/badge/Steam_Workshop-3861377380-1b2838" alt="Steam Workshop puslapis"></a>
  <a href="https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center/actions/workflows/checks.yml"><img src="https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center/actions/workflows/checks.yml/badge.svg" alt="Automatinių patikrų būsena"></a>
</p>

Pažangus FortressCraft Phoenix grafikos valdymo modas. Viename žaidimo meniu jis suteikia **48 nustatymus** atspindžiams, šviesoms, spalvoms, šešėliams, rūkui ir vaizdo efektams. Pakeitimas matomas iškart, žaidimo failai nekeičiami, o kiekvieną reikšmę galima grąžinti į žaidimo pradinę.

**Projekto autorius: Ridas**

| | |
| --- | --- |
| Stabili versija | **0.2.1 Public Edition** |
| Žaidimas | FortressCraft Phoenix 1.00d Early Access, Unity 6000.2.7f2, HDRP 17.2 |
| Atsisiųsti | [GitHub Releases](https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center/releases) |
| Steam Workshop | [Phoenix Control Center](https://steamcommunity.com/sharedfiles/filedetails/?id=3861377380) |
| Dokumentai | [docs/README.md](docs/README.md) |

## Turinys

- [📌 Projekto būsena](#-projekto-būsena)
- [✨ Pagrindinės funkcijos](#-pagrindinės-funkcijos)
- [🎛️ Meniu ir valdymas](#️-meniu-ir-valdymas)
- [🔗 Share Settings](#-share-settings)
- [🖼️ Vaizdų galerija](#️-vaizdų-galerija)
- [🏗️ Projekto architektūra](#️-projekto-architektūra)
- [📂 Projekto struktūra](#-projekto-struktūra)
- [🖥️ Testavimo kompiuteris](#️-testavimo-kompiuteris)
- [🧪 Testavimo sąlygos](#-testavimo-sąlygos)
- [📊 Testavimo rezultatai](#-testavimo-rezultatai)
- [🛠️ Svarbiausių pataisymų istorija](#️-svarbiausių-pataisymų-istorija)
- [📥 Atsisiuntimas ir diegimas](#-atsisiuntimas-ir-diegimas)
- [🛠️ Kompiliavimas iš programos kodo](#️-kompiliavimas-iš-programos-kodo)
- [⚠️ Žinomi apribojimai](#️-žinomi-apribojimai)
- [🔗 Susijęs projektas](#-susijęs-projektas)
- [🗺️ Tolesnis vystymas](#️-tolesnis-vystymas)
- [👤 Projekto autorius](#-projekto-autorius)

## 📌 Projekto būsena

| Dalis | Būsena |
| --- | --- |
| 0.2.1 Public Edition | ✅ Stabili. Pataisytą Reflections meniu Ridas patikrino žaidime ir patvirtino 2026-12-25 |
| Steam Workshop | ✅ Paskelbta ir patikrinta 2026-12-25. Prenumeratos bandymas žaidime dar neatliktas |
| Palaikomas žaidimas | FortressCraft Phoenix 1.00d Early Access |
| Kūrimas | ⏸️ Sustabdytas po 0.2.1. Tęsiama tik Rido nurodymu |

| Baigtas etapas | Versija |
| --- | --- |
| Atskirtas nuo sujungto modo 0.3.17, visos reikšmės sutampa su juo | 0.1.0 |
| Išsaugoti nustatymai veikia be meniu, Mod Enabled, vaikščiojimas su meniu, pašalinta Diagnostics | 0.2.0 |
| Stabili Reflections kategorija | 0.2.1 |
| Tas pats Workshop puslapis atnaujintas iš senojo 0.3.3 į 0.2.1 | 0.2.1 |

Išsamiau: [PROJECT_STATUS.md](PROJECT_STATUS.md). Ribos: [Žinomi apribojimai](#️-žinomi-apribojimai).

## ✨ Pagrindinės funkcijos

Po įdiegimo nieko nekeičiama: kiekvienas nustatymas pradeda nuo žaidimo reikšmės.

| Kategorija | Nustatymų | Ką galima keisti |
| --- | ---: | --- |
| 🪞 **Reflections** | 5 | Grindų atspindžiai ir jų stiprumas, ekrano erdvės atspindžiai, šiurkštumo filtras, lempų blizgesys grindų atspindyje |
| 🔦 **Spot Lights** | 3 | Prožektorių blizgesys, jo stiprumas ir švelnumas |
| 💡 **Point Lights** | 2 | Taškinių šviesų blizgesio stiprumas ir švelnumas |
| 🔆 **Surface Lighting** | 1 | Visų tiesioginių šviesų blizgesys ant paviršių |
| 🎨 **Colors** | 5 | Sodrumas, kontrastas, temperatūra, atspalvis, spalvų poslinkis |
| ☀️ **Lighting** | 13 | Ekspozicija, išsklaidyta šviesa, aplinkos užstojimas, saulė, jos spalva ir šešėliai, kontaktiniai šešėliai |
| 🌫️ **Atmosphere** | 8 | Rūko tankis, tūrinis rūkas, rūko ir dangaus rūko spalva |
| 🎬 **Post Processing** | 11 | Bloom, plėvelės grūdėtumas, chromatinė aberacija, lauko gylis, tonų perteikimas |
| **Iš viso** | **48** | |

Kiekvieno nustatymo paskirtis, ribos ir priklausomybės: **[docs/SETTINGS.md](docs/SETTINGS.md)**.

## 🎛️ Meniu ir valdymas

| Veiksmas | Kas vyksta |
| --- | --- |
| **NUM /** | Atidaro ir uždaro meniu. Uždaro ir **Esc** |
| **Dešinysis pelės mygtukas** | Perjungia tarp meniu ir vaikščiojimo. Meniu lieka atidarytas, kamera ir ėjimas veikia, statyba, kasimas ir mašinos išjungti |
| **Alt+Tab** arba žaidimo pauzė | Meniu pasislepia, grįžus vėl atsiranda |
| **Mod Enabled** | OFF iškart grąžina žaidimo vaizdą, nustatymai išlieka |
| Rodyklė ↩ prie eilutės | Grąžina vieną nustatymą |
| **Restore Game Defaults** | Grąžina visus šio modo nustatymus |

- **Automatinis taikymas.** Išsaugoti nustatymai pradeda veikti įkėlus pasaulį, meniu atidaryti nereikia.
- **Atmintis.** Paskutinė kategorija prisimenama ir paleidus žaidimą iš naujo. Slinkties vieta kiekvienoje kategorijoje prisimenama, kol žaidimas įjungtas.
- **Žymės.** Baltas trikampis rodo žaidimo reikšmę, oranžinis pavadinimas – pakeistą nustatymą.
- Jei NUM / jau priskirtas žaidimo veiksmui, meniu juo neatsidaro.

## 🔗 Share Settings

Visi 48 nustatymai telpa į vieną tekstinį kodą `PCC1-…`, iki 183 ženklų. Jį galima nusiųsti kitam žaidėjui.

| Žingsnis | Mygtukas |
| --- | --- |
| 1. Nukopijuoti savo nustatymus | **Copy** |
| 2. Įklijuoti gautą kodą | **Paste** |
| 3. Patikrinti, ar kodas sveikas ir tinka | **Validate** |
| 4. Pamatyti, kas pasikeis | **Preview** |
| 5. Pritaikyti. Pavyksta viskas arba nieko | **Apply** |
| 6. Grąžinti ankstesnius nustatymus, net perkrovus žaidimą | **Undo** |

0.1.0 ir 0.2.0 kodai tinka. Senojo sujungto modo ir Phoenix Global Illumination kodai atmetami su paaiškinimu. Viskas veikia be interneto, iškarpinė skaitoma tik paspaudus mygtuką. Formatas: [docs/technical/SHARE_SETTINGS.md](docs/technical/SHARE_SETTINGS.md).

## 🖼️ Vaizdų galerija

Kilmė, versijos ir sąlygos: [docs/images/README.md](docs/images/README.md).

### Tikros nuotraukos

| Reflections, 0.2.1 | Share Settings, 0.2.1 |
| --- | --- |
| ![Reflections kategorija su visomis penkiomis eilutėmis](docs/design/Steam-Workshop/02-Reflections-Settings.png) | ![Share Settings su 48 nustatymais](docs/design/Steam-Workshop/03-Share-Settings.png) |

**Bazė: prožektoriai, taškinės šviesos ir grindys** (0.3.3 laikotarpis, tikslūs nustatymai neužrašyti)

![Bazė su robotu, žalia ir raudona šviesa](docs/images/gameplay/01-base-robot-lights.jpg)

**Bazė: lempų atspindžiai grindyse** (0.3.3 laikotarpis, tikslūs nustatymai neužrašyti)

![Bazė prie išėjimo, lempų atspindžiai grindyse](docs/images/gameplay/02-base-floor-reflections.jpg)

Spalvų, saulės šešėlių, rūko ir vaizdo efektų palyginimų dar nėra. Jų neišgalvojome.

### Reklaminis paveikslas (ne žaidimo nuotrauka)

Kairėje **AFTER (WITH MOD)** – sumažinti atspindžiai, dešinėje **BEFORE (WITHOUT MOD)** – pernelyg stiprūs. Tokia tvarka sumanyta.

![Reklaminis palyginimas: AFTER kairėje, BEFORE dešinėje](docs/design/Steam-Workshop/01-Phoenix-Control-Center-Showcase.jpg)

<details>
<summary>Techninių testų medžiaga (istorinės versijos)</summary>

**Mirganti Reflections kategorija.** Klaida buvo 0.2.0, ištaisyta 0.2.1. Diagrama iš testų žurnalų, žaidimo nuotraukos su klaida nėra.
![0.2.0 ir 0.2.1 palyginimas](docs/images/testing/03-reflections-flicker-0.2.0-0.2.1.svg)

**Dingstančios eilutės, 0.3.3.** Istorinė tikra nuotrauka: matomos tik trys Reflections eilutės iš penkių, nes tuomet meniu slėpė tai, ko žaidimas tuo metu nenaudojo. Nuo 0.2.1 visos penkios lieka vietoje.
![0.3.3 Reflections su trimis eilutėmis](docs/images/testing/01-menu-0.3.3-reflections-three-rows.jpg)

**Grafikos nustatymai, 0.3.3.** Istorinis meniu. Matyti žaidimo reikšmės žymės ir atstatymo rodyklės.
![0.3.3 Colors kategorija](docs/images/testing/02-menu-0.3.3-colors.jpg)

</details>

## 🏗️ Projekto architektūra

```mermaid
flowchart TD
    L["Žaidimo modų įkroviklis<br/>FortressCraftMod"] --> M["Mod.cs<br/>paleidimas, kameros įvykiai, pasaulio keitimas"]
    M --> U["Meniu<br/>Surface, MenuLife, NUM /"]
    M -->|"įkėlus pasaulį, be meniu"| S
    U <--> S["Nustatymai<br/>lights-v1.cfg, graphics-v1.cfg"]
    U <--> H["Share Settings<br/>PCC1 kodas, Preview, Undo"]
    H <--> S
    X["Mod Enabled"] --> M
    S --> R["Šviesų dalis<br/>Reflections, Spot, Point, Surface"]
    S --> G["Grafikos dalis<br/>Colors, Lighting, Atmosphere, Post"]
    P["Grindų zondai<br/>atsiranda ir dingsta einant"] --> R
    R --> C["Kameros SSR ir blizgesys,<br/>zondo stiprumas ir filtras"]
    R --> B["Privati šviesų buferio kopija<br/>tik šiai kamerai ir grindų zondui"]
    G --> V["HDRP reikšmės kameros atvaizdavimo metu,<br/>po kadro grąžinamos"]
    C --> K["Unity HDRP kadras"]
    B --> K
    V --> K
```

- **Įkėlimas.** Tik paties žaidimo modų įkroviklis. BepInEx, Harmony ar kitokio kodo įterpimo nėra.
- **Paleidimas.** Kai žaidėjas ir kamera pasaulyje, modas pats pritaiko išsaugotas reikšmes. Meniu tam nereikalingas.
- **Ištekliai.** Žaidimas grindų zondus išjungia ir vėl įjungia. Modas jų laukia, o meniu eilutės nuo to nepriklauso.
- **Savybių nuosavybė.** Kiekviena HDRP savybė turi vieną šeimininką. Phoenix Global Illumination nekeičia nė vienos iš šio modo savybių.
- **Pagarba žaidimui.** Jei reikšmę perrašo žaidimas ar kitas modas, šis modas nusileidžia.
- **Viena versija.** Public Edition neturi diagnostikos, Live Tuning ar kūrimo sąsajų. Jų nėra ir pačiame DLL.

Išsamiai: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## 📂 Projekto struktūra

| Vieta | Turinys |
| --- | --- |
| [src/](src/) | Modo kodas: [Mod.cs](src/Mod.cs), `lights` (atspindžiai ir šviesos), `graphics` (HDRP reikšmės), `menu`, `settings` |
| [tests/](tests/) | Testai be žaidimo: šviesos, paleidimas, tikras meniu langas, Share Settings, DLL auditas |
| [tools/](tools/) | Pakavimas, paketų ir saugyklos patikros, Workshop atnaujinimas |
| [docs/](docs/README.md) | Architektūra, nustatymai, testavimas, tyrimai, nuotraukos |
| [releases/](releases/README.md) | Versijų būsenos, pakeitimai ir kontrolinės sumos. ZIP failai yra Releases |
| [archive/](archive/README.md) | Senojo modo 0.3.3 kodas |

Taisyklės žmonėms ir DI agentams: [AGENTS.md](AGENTS.md), [CONTRIBUTING.md](CONTRIBUTING.md). Saugumas: [SECURITY.md](SECURITY.md).

## 🖥️ Testavimo kompiuteris

| Komponentas | Specifikacija |
| --- | --- |
| 🎮 Vaizdo plokštė | NVIDIA GeForce RTX 4090 — 24 GB |
| ⚙️ Procesorius | Intel Core i9-10900K |
| 💾 Operatyvioji atmintis | 64 GB DDR4 |
| 🖥️ Monitorius | ASUS ROG Swift PG42UQ OLED |
| 📺 Raiška | 3840 × 2160 (4K) |
| 🪟 Operacinė sistema | Windows 11 Pro |
| ⚡ Grafikos API | DirectX 12 |
| 🛠️ Unity | 6000.2.7f2 |
| 🎮 Žaidimo versija | FortressCraft Phoenix 1.00d Early Access |

Su kita įranga modas netikrintas.

## 🧪 Testavimo sąlygos

**Bendra etaloninė konfigūracija:** pradiniai žaidimo grafikos nustatymai, rūkas išjungtas, 4K.

Tai nereiškia, kad taip vyko kiekvienas bandymas. Kur sąlygos neužrašytos, tai ir parašyta. Bandymai be žaidimo naudoja tikrą modo kodą su imituotu Unity, HDRP ir žaidimu, todėl vaizdo jie nepatvirtina. Išsamiau: [docs/testing/README.md](docs/testing/README.md).

## 📊 Testavimo rezultatai

| Žyma | Reikšmė |
| --- | --- |
| PASS OFFLINE | Praėjo testai be žaidimo |
| PASS LIVE | Patikrinta žaidime |
| PARTIAL / FAIL | Patikrinta dalis / nepavyko |
| BLOCKED / NOT TESTED | Negalima patikrinti / netikrinta |

| Patikra, 0.2.1 | Būsena |
| --- | --- |
| Reflections meniu pataisa | ✅ **PASS LIVE**, patvirtino Ridas. 67 patikros PASS OFFLINE |
| Automatinis paleidimas be meniu | ✅ PASS OFFLINE. Žaidime matyta 0.2.0 žurnale |
| Nustatymų išsaugojimas ir grąžinimas | ✅ PASS OFFLINE |
| Meniu: vaikščiojimas, Alt+Tab, Mod Enabled, pasaulio keitimas | ✅ PASS OFFLINE, 96 patikros kartu su paleidimu |
| Dingstantys ir grįžtantys grindų zondai | ✅ PASS OFFLINE, 200 pasivaikščiojimų |
| Grafikos reikšmės prieš 0.3.17 | ✅ PASS OFFLINE, 890 kadrų, 0 skirtumų |
| Share Settings, 0.1.0 kodai ir Public Edition DLL auditas | ✅ PASS OFFLINE, 79 patikros |
| Workshop paketas atsisiųstas per Steam | ✅ Sutampa su išsiųstu baitas į baitą |
| Kartu su Phoenix Global Illumination | 🟡 PARTIAL: reikšmės PASS OFFLINE, visas bandymas žaidime neatliktas |
| Ground reflections OFF kambariuose | 🟡 PARTIAL: žaidimas gali reikšmę atsiimti |
| Našumas, kita įranga, Workshop prenumerata žaidime | ⚪ NOT TESTED |

Istorinis rezultatas: **0.2.0 – ❌ FAIL LIVE** dėl mirgančios Reflections kategorijos.

## 🛠️ Svarbiausių pataisymų istorija

### Nustatymai laukė meniu (0.1.0 → 0.2.0)

Išsaugotos reikšmės buvo pritaikomos tik pirmą kartą atidarius meniu. Tai parodė Rido žaidimo žurnalai, o klaidą atkūrė testas. Nuo 0.2.0 jos taikomos, kai tik pasaulyje yra žaidėjas ir kamera, taip pat vėliau atsiradusiems grindų zondams ir kitame pasaulyje.

### Mirganti Reflections kategorija (0.2.0 → 0.2.1)

**Kas buvo negerai 0.2.0:**

- Žaidimas grindų atspindį perpiešia ne kas kadrą, o kas 1–4 kadrus.
- Modas po dviejų kadrų be naujo atvaizdo manė, kad atspindžio nebėra.
- Capture specular eilutė dėl to nuolat dingdavo ir atsirasdavo.
- Kiekvieną kartą meniu persidėliodavo, todėl nutrūkdavo slankikliai ir pradingdavo paspaudimai.
- Nutolus nuo bazės dingdavo visos Reflections eilutės.

**Kaip veikia 0.2.1:**

- Visos penkios eilutės visada lieka vietoje.
- Trumpa pertrauka nebelaikoma išteklio dingimu: laukiama iki 30 kadrų.
- Išteklių paieška atskirta nuo meniu eilučių.
- Žaidėjo reikšmės išsaugomos ir pritaikomos, kai grindys vėl atsiranda.
- Jei nustatymas tuo metu neveikia, eilutė parašo kodėl.

| Bandymas be žaidimo, grindys perpiešiamos kas 3 kadrus | 0.2.0 | 0.2.1 |
| --- | ---: | ---: |
| Eilutės dingo arba atsirado per 600 kadrų | 400 | 0 |
| Suveikė paspaudimų iš 60 | 0 | 60 |
| Nenutrūkę tempimo žingsniai iš 30 | 2 | 30 |
| Capture specular pritaikytas atvaizdų iš 80 | 0 | 80 |

Tas pats testas su 0.2.0 kodu: 10 klaidų iš 21 patikros. Su 0.2.1: 67 patikros be klaidų. Visa istorija: [CHANGELOG.md](CHANGELOG.md), pamokos: [docs/LESSONS_LEARNED.md](docs/LESSONS_LEARNED.md).

## 📥 Atsisiuntimas ir diegimas

**Public Edition** yra vienintelė šio modo atmaina žaidėjams: visi grafikos nustatymai, be kūrimo ir diagnostikos sąsajų. Pasirinkite **vieną** būdą.

**Per Steam:** užsiprenumeruokite [Phoenix Control Center](https://steamcommunity.com/sharedfiles/filedetails/?id=3861377380), žaidimo Mods meniu įjunkite modą ir patvirtinkite įspėjimą dėl trečiųjų šalių kodo.

**Ranka:**

1. Uždarykite žaidimą.
2. Ištrinkite seną aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixControlCenter\1`, jei jis yra. Nustatymai laikomi kitur ir išliks.
3. Iš [0.2.1 Release](https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center/releases/tag/v0.2.1) atsisiųskite ZIP ir išskleiskite į `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods`. Turi atsirasti `Mods\InferSSD.PhoenixControlCenter\1\mod.config`.
4. Paleiskite žaidimą, įjunkite modą ir patvirtinkite įspėjimą.
5. Įkelkite pasaulį ir paspauskite **NUM /**.

> ⚠️ **Senasis modas turi būti pašalintas.** `InferSSD.PhoenixReflections` („Advanced Graphics Control Center“ 0.3.3 ir bandomosios 0.3.x) keičia tas pačias reikšmes tuo pačiu mygtuku. Jo numeris didesnis, bet jis **senesnis**. Jei jį diegėte ranka, ištrinkite aplanką. Senojo modo nustatymai neperkeliami.

**Grįžimas:** pakartokite 1–4 žingsnius su kitos versijos ZIP. 0.1.0 ir 0.2.0 nustatymų failai tokie patys, bet abi turi žinomų klaidų ir laikomos tik archyvui. **Pašalinimas:** ištrinkite modo aplanką arba atsisakykite prenumeratos.

## 🛠️ Kompiliavimas iš programos kodo

Reikia **.NET 10 SDK**, **PowerShell 7**, **Python 3** ir įdiegto žaidimo. Žaidimo bibliotekų saugykloje nėra ir nebus: kompiliatorius jas skaito tiesiai iš žaidimo aplanko, kurį nurodo `GamePath`.

```powershell
# Tik modas
dotnet build src -c Release -p:GamePath="<žaidimo aplankas>"

# Modas ir visi testai be žaidimo (kelias nurodomas aplinkos kintamuoju)
$env:GamePath = "<žaidimo aplankas>"
pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<data>-<darbas>/tests

# Paketas ir jo kontrolinės sumos, tada visų paketų patikra
python -I tools/Package.py logs/<data>-<darbas>
python -I tools/verify-releases.py
```

`Package.py` pakuoja tik ką tik patikrintą DLL ir atsisako perrašyti esamą versiją. Jam reikia testų su `-GiProject`. Visi žingsniai, dalys be žaidimo ir kaip atkurti išleistus DLL baitas į baitą: [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md).

GitHub Actions vykdo tik tai, kam nereikia žaidimo. Modo DLL ten nekompiliuojamas, vaizdas ir GPU netikrinami.

## ⚠️ Žinomi apribojimai

- **Ground reflections OFF kambariuose** gali negalioti: žaidimas ten kas kadrą rašo savo reikšmę. Meniu apie tai praneša, jūsų reikšmė išsaugoma.
- **Screen space reflections** veikia tik tada, kai šis efektas įjungtas pačiame žaidime.
- Kitose kategorijose eilutė matoma tik tada, kai žaidimas tuo metu naudoja tą efektą.
- Nelaikykite atidarytų abiejų meniu, šio ir Phoenix Global Illumination: pradėjus eiti, vienas gali uždaryti kitą.
- Visas suderinamumas su Phoenix Global Illumination žaidime nepatikrintas.
- Kita įranga ir atskirų efektų kaina vaizdo plokštei netikrinta.
- Žaidimo atnaujinimui pakeitus HDRP, taškinių šviesų ir prožektorių eilutės bus paslėptos, o Capture specular neveiks, kol bus patikrinta iš naujo.
- Lango pavadinimas su žaidimo šriftu liečia versijos numerį (tik išvaizda).

Visas sąrašas: [docs/KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md).

## 🔗 Susijęs projektas

[Phoenix Global Illumination](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination) ([Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3862933689)) yra atskiras Rido projektas.

| Control Center | Global Illumination |
| --- | --- |
| Pažangus žaidimo grafikos derinimas: 48 nustatymai | GI, GI Light Falloff, Eye Adaptation, Natural Vision, Adaptive Light Glare |
| Meniu: NUM / | Meniu: NUM * |

Projektai prižiūrimi atskirai ir vienas kito nereikalauja. Jų kodas, nustatymai ir planai nesujungti. Kartu jie keičia skirtingas HDRP reikšmes, tačiau suderinamumo ribos lieka galioti.

## 🗺️ Tolesnis vystymas

Nauja versija nepradėta ir terminų nėra. Atviri darbai: atspindžiai kambariuose, dviejų meniu elgsena, našumo ir kitos įrangos patikra, daugiau tikrų nuotraukų. Kaip tęsti: [PROJECT_RESUME.md](PROJECT_RESUME.md). Užduotys: [Issues](https://github.com/RidasLT/FortressCraft-Phoenix-Control-Center/issues).

## 👤 Projekto autorius

**Ridas**

Kuriant naudojami DI programavimo asistentai. Jie yra įrankiai, ne autoriai. `InferSSD` modo ID ir failų pavadinimuose yra tik techninis identifikatorius.

Atvirojo kodo licencijos nėra, visos teisės priklauso autoriui. FortressCraft Phoenix, Unity ir kiti pavadinimai priklauso jų savininkams.
