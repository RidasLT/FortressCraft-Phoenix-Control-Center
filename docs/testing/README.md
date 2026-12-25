# Testavimas

**Projekto autorius: Ridas**

Kaip paleisti testus: [DEVELOPMENT](../DEVELOPMENT.md). Čia – kas buvo tikrinta, kokiomis sąlygomis ir kas gauta.

| Žyma | Reikšmė |
| --- | --- |
| PASS OFFLINE | Tikras modo kodas praėjo testus be žaidimo, su imituotu Unity, HDRP ir žaidimu |
| PASS LIVE | Patikrinta žaidime |
| PARTIAL / FAIL | Patikrinta dalis / nepavyko |
| BLOCKED / NOT TESTED | Negalima patikrinti / netikrinta |

## Sąlygos

| | |
| --- | --- |
| Kompiuteris | RTX 4090 24 GB, Intel Core i9-10900K, 64 GB DDR4, ASUS ROG Swift PG42UQ OLED, 3840 × 2160, Windows 11 Pro |
| Programinė įranga | FortressCraft Phoenix 1.00d Early Access, Unity 6000.2.7f2, HDRP 17.2, DirectX 12 |
| Bendra etaloninė konfigūracija | Pradiniai žaidimo grafikos nustatymai, rūkas išjungtas |

Etaloninė konfigūracija nėra kiekvieno bandymo aprašas. Rido 0.2.1 bandymo grafikos nustatymai atskirai neužrašyti.

## 0.2.1 be žaidimo

2026-12-25, visos patikros be klaidų, kompiliavimas be įspėjimų. Tas pats rezultatas pridėtas prie [stabilaus paketo](../../releases/stable/v0.2.1/extra/tests-SUMMARY.txt).

| Dalis | Ką tikrina | Rezultatas | GitHub Actions |
| --- | --- | ---: | :---: |
| `Suites` | Atspindžiai, prožektoriai, taškinės šviesos, nustatymų failai | 10 rinkinių | ✅ |
| `HostTests host` | Paleidimas be meniu, Mod Enabled, kitas pasaulis, vaikščiojimas, Alt+Tab, grindų zondai | 96 | ✅ |
| `HostTests sweep` | Visi grafikos nustatymai prieš 0.3.17: 890 kadrų, 0 skirtumų | 3 | ✅ |
| `MenuTests` | Tikras meniu langas: mirgėjimas, paspaudimai, tempimas, kambarys, nutolimas nuo bazės | 67 | ✅ |
| `geometry` | Lango vieta, slinktis, slankikliai šešiomis raiškomis | PASS | ✅ |
| `ShareTests` | Share Settings, `mod.config`, 0.1.0 ir 0.2.0 kodai, Public Edition DLL auditas | 79 | reikia žaidimo |
| `Layout` | Tekstų pločiai su Arial ir Segoe UI | 392 | reikia žaidimo |
| `coexist` | Kartu su Phoenix Global Illumination 0.1.5 ekspozicijos kodu | 9 | reikia kito projekto |

Ko šie testai **neparodo:** tikro vaizdo, šviesų apdorojimo vaizdo plokštėje, žaidimo šrifto ir tikro UI Toolkit.

## Žaidime

| Versija | Kas tikrinta | Būsena |
| --- | --- | --- |
| 0.2.1 | Pataisyta Reflections kategorija, patvirtino Ridas 2026-12-25 | ✅ PASS LIVE |
| 0.2.0 | Reflections kategorija mirgėjo, spustelėjimai dingdavo | ❌ FAIL LIVE |
| 0.2.0 | Nustatymai pritaikyti dar neatidarius meniu, matyti Rido žurnale | ✅ PASS LIVE |
| 0.1.0 | Modas veikė, bet nustatymai laukė meniu | 🟡 PARTIAL |
| 0.3.3, pirmtakas | Patikrino ir patvirtino Ridas 2026-12-23 | ✅ PASS LIVE |
| 0.2.2, pirmtakas | Prožektorių blyksnio švelnumas | ✅ PASS LIVE |
| 0.1.0, pirmtakas | Grindų atspindžio stiprumas ir bendras blizgesys, [ataskaita](../research/CC_0_1_LIVE_REFLECTIONS.md) | ✅ PASS LIVE |

## Mirgėjimo įrodymas

Tas pats testas su senu ir nauju kodu. Žurnalai laikomi autoriaus kompiuteryje.

| 600 kadrų, 60 paspaudimų, 30 tempimo žingsnių | 0.2.0, kas 3 kadrus | 0.2.0, kas 4 kadrus | 0.2.1 |
| --- | ---: | ---: | ---: |
| Eilučių pasikeitimai | 400 | 300 | 0 |
| Suveikę paspaudimai | 0 | 30 | 60 |
| Nenutrūkę tempimo žingsniai | 2 | 0 | 30 |

![Diagrama iš testų žurnalų](../images/testing/03-reflections-flicker-0.2.0-0.2.1.svg)

Kiti „raudoni“ testai: 0.1.0 kodas paleidimo teste davė 2 klaidas iš 38 patikrų, 0.2.0 kodas meniu teste – 10 iš 21.

## Netikrinta

- Visas naudojimas žaidime kartu su Phoenix Global Illumination.
- Kitos vaizdo plokštės, procesoriai, raiškos ir HDR ekranai.
- Atskirų nustatymų kaina vaizdo plokštei.
- Workshop versija kaip prenumeratoriaus. Atsisiųsti failai sutampa su išsiųstais, bet žaidime ji neįkelta.
- Point softness ir Capture specular poveikis vaizdui užfiksuotas tik žurnaluose.
- Kelių žaidėjų žaidimas.
