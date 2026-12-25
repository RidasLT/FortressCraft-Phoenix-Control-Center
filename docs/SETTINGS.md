# 48 nustatymai

**Projekto autorius: Ridas**

Sąrašas pagal 0.2.1 kodą (`src/lights/Reflections.cs`, `src/graphics/GraphicsSetup.cs`, `src/graphics/ShadowOptions.cs`). Pavadinimai tokie kaip meniu. Tą patį sąrašą, ribas ir tvarką turi Share Settings kodas.

**Pradinė reikšmė** visur yra žaidimo reikšmė: nepakeistas nustatymas nieko nerašo. „% žaidimo“ reiškia dalį nuo to, ką žaidimas tuo metu naudoja, todėl 100 % – be pakeitimo.

**Kada matoma.** Reflections eilutės matomos visada ir pačios parašo, jei tuo metu neveikia. Kitų kategorijų eilutė matoma tik tada, kai žaidimas tą efektą naudoja.

## 🪞 Reflections · 5

| Nustatymas | Paskirtis | Ribos | Priklauso nuo |
| --- | --- | --- | --- |
| Ground reflections | Blizgių bazės grindų atspindys | ON / OFF | Grindų zondo. Kambariuose žaidimas OFF gali atsiimti |
| Floor intensity | Grindų atspindžio stiprumas | 0–100 % žaidimo | Ground reflections ON |
| Screen space reflections | Atspindžiai iš ekrano vaizdo | ON / OFF | Efektas turi būti įjungtas pačiame žaidime. Modas jį gali tik išjungti |
| Floor roughness filter | Sulieja grindų atspindį pagal paviršiaus šiurkštumą | ON / OFF | Ground reflections ON ir Floor intensity virš 0. Kur žaidimas jau filtruoja, nieko nekeičia |
| Capture specular | Lempų blizgesys pačiame grindų atspindžio vaizde | 0–100 % žaidimo | Ground reflections ON, Floor intensity virš 0, zondo vaizde yra lempų |

## 🔦 Spot Lights · 3

| Nustatymas | Paskirtis | Ribos | Priklauso nuo |
| --- | --- | --- | --- |
| Spotlight specular | Prožektorių blizgesys visuose vaizduose | ON / OFF | Yra šviečiančių prožektorių |
| Spot specular level | Prožektorių blizgesio stiprumas žaidėjo kameroje | 0–100 % žaidimo | Spotlight specular ir Direct specular ON |
| Spotlight highlight softness | Blyksnio švelnumas: mažiausias šiurkštumas, ne stiprumas | 0–100 %, 0 = žaidimo | Tos pačios. Kai stiprumas 0 %, poveikio nematyti |

## 💡 Point Lights · 2

| Nustatymas | Paskirtis | Ribos | Priklauso nuo |
| --- | --- | --- | --- |
| Point specular | Taškinių šviesų blizgesio stiprumas | 0–100 % žaidimo | Direct specular ON, yra taškinių šviesų |
| Point softness | Taškinių šviesų blyksnio švelnumas | 0–100 %, 0 = žaidimo | Tos pačios |

## 🔆 Surface Lighting · 1

| Nustatymas | Paskirtis | Ribos | Priklauso nuo |
| --- | --- | --- | --- |
| Direct specular | Visų tiesioginių šviesų blizgesys ant paviršių | ON / OFF | Kai OFF, neveikia prožektorių ir taškinių šviesų slankikliai |

## 🎨 Colors · 5

Reikia įjungto žaidimo spalvų derinimo.

| Nustatymas | Paskirtis | Ribos |
| --- | --- | --- |
| Saturation | Sodrumas | −100…100 |
| Contrast | Kontrastas | −100…100 |
| Temperature | Šaltesnis arba šiltesnis vaizdas | −100…100 |
| Tint | Žalias arba purpurinis atspalvis | −100…100 |
| Hue shift | Visų spalvų poslinkis | −180…180° |

## ☀️ Lighting · 13

| Nustatymas | Paskirtis | Ribos | Priklauso nuo |
| --- | --- | --- | --- |
| Exposure comp. | Bendras šviesumas | −5…5 EV | Ekspozicijos valdymo |
| Indirect diffuse | Išsklaidyta aplinkos šviesa | 0–200 % | – |
| AO intensity | Kampų ir plyšių patamsinimas | 0–4 | Aplinkos užstojimas žaidime įjungtas |
| AO radius | Patamsinimo plotis | 0,25–5 m | AO intensity virš 0 |
| Sun intensity | Saulės stiprumas | 0–100 % žaidimo | Aktyvios saulės |
| Sun color R, G, B | Saulės spalva, trys nustatymai | 0–255 | Aktyvios saulės |
| Sun shadows | Saulės šešėlių stiprumas | 0–100 % žaidimo | Saulė meta šešėlius |
| Sun softness | Saulės šešėlių krašto švelnumas | 25–200 % žaidimo | Minkštų šešėlių ir aukštos jų kokybės |
| Contact shadows | Smulkūs šešėliai prie paviršių | ON / OFF | Žaidimas juos priskyrė bent vienai šviesai |
| Contact intensity | Jų stiprumas | 0–100 % | Contact shadows ON |
| Contact distance | Iki kokio atstumo jie matomi | 1–200 m | Contact shadows ON |

## 🌫️ Atmosphere · 8

Reikia, kad žaidimas toje vietoje naudotų rūką.

| Nustatymas | Paskirtis | Ribos | Priklauso nuo |
| --- | --- | --- | --- |
| Fog density | Rūko tankis. 0 % išjungia visą kameros rūką | 0–200 % vietos rūko | – |
| Volumetric fog | Tūrinis rūkas | ON / OFF | Matomas ten, kur žaidimas jį naudoja. Modas jį gali tik išjungti |
| Fog color R, G, B | Rūko spalva, trys nustatymai | 0–255 | Žaidimas naudoja pastovią spalvą |
| Sky fog tint R, G, B | Dangaus spalvos rūko atspalvis, trys nustatymai | 0–255 | Žaidimas naudoja dangaus spalvą |

Fog color ir Sky fog tint kartu nematomi: tai du žaidimo režimai.

## 🎬 Post Processing · 11

| Nustatymas | Paskirtis | Ribos | Priklauso nuo |
| --- | --- | --- | --- |
| Bloom | Švytėjimas aplink ryškias vietas | ON / OFF | Bloom žaidime |
| Bloom intensity | Jo stiprumas | 0–100 % | – |
| Bloom threshold | Nuo kokio ryškumo švyti | 0–20 | Bloom intensity virš 0 |
| Film grain | Plėvelės grūdėtumas | ON / OFF | Grūdėtumo efekto |
| Grain intensity | Jo stiprumas | 0–100 % | – |
| Grain response | Kiek mažiau grūdėtumo šviesiose vietose | 0–100 % | Grain intensity virš 0 |
| Chromatic aberration | Spalvoti kraštai vaizdo pakraščiuose | ON / OFF | Efekto žaidime |
| Aberration | Jų stiprumas | 0–100 % | – |
| Depth of field | Tolio ar artumo suliejimas | ON / OFF | Žaidimas efektą tuo metu naudoja |
| Focus distance | Fokuso atstumas | 0,1–100 m | Fizinės kameros režimo |
| Tonemapping | Tonų perteikimas | None, Neutral, ACES | Neveikia, kai ekranas rodo HDR |

Įjungus Bloom, Film grain ar Chromatic aberration, kai jų stiprumas 0, nustatoma 25 %, 15 % arba 10 %.

## Kur laikoma

`%USERPROFILE%\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\PhoenixControlCenter`: `lights-v1.cfg` (pirmos keturios kategorijos) ir `graphics-v1.cfg` (kitos keturios). Failų savybės ir jų rašymo tvarka: [ARCHITECTURE.md](ARCHITECTURE.md).
