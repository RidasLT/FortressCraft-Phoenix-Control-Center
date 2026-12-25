# 0.1.0 palyginimas su bendra 0.3.17

Viskas tikrinta be žaidimo. Testai vaizdo neatvaizduoja: tikrinamos reikšmės, kurias gautų HDRP, ir meniu būsenos.

| Dalis | Kaip palyginta | Rezultatas |
| --- | --- | --- |
| Colors, Lighting, Atmosphere, Post Processing | Nepakeistas 0.3.17 kodas ir šis modas paleisti su tais pačiais pakaitalais. 37 nustatymai, iki penkių reikšmių, žaidimo reikšmė, atsitiktiniai deriniai, atstatymas, keturios žaidimo būsenos | 890 kadrų, 0 skirtumų. Po kiekvieno kadro grąžintos žaidimo reikšmės |
| Reflections, Spot, Point, Surface Lighting | Failai sutampa su 0.3.17, pakeisti tik vardai ir žurnalo funkcija. Dešimt senų rinkinių | be klaidų: 17, 27, 23, 29, 28 ir 42 patikros, 648 ir 12 derinių, 8 šviesų tipai × 101 lygis |
| Kartu su GI modu | Šis modas ir Phoenix Global Illumination 0.1.0 ekspozicijos kodas viename kadre, palyginta su 0.3.17, kur viską darė vienas skydelis | 60 rinkinių × 110 kadrų × 2 įkėlimo tvarkos, 0 skirtumų |
| Kontrolinis bandymas | Šio modo funkcija tyčia perkelta po GI | 38 rinkiniai skiriasi, tamsoje iki 4,03 EV. Taigi testas tvarkos klaidą pastebi |
| Share Settings | 200 atsitiktinių eksportų ir importų, 90 gedimo taškų importo viduryje, 203 reikšmės už ribų, 20 000 atsitiktinių tekstų | be klaidų |
| Meniu | Kategorijos, eilutės ir ribos pagal sąrašą, tekstų pločiai | 54 eilutės, 356 tekstai, be klaidų |

Senuose rinkiniuose pakeistas nustatymų failo formatas. Pašalintos patikros, skirtos senų formatų perkėlimui ir GI prijungimo sąsajai, nes tų dalių nebėra.

## Tyčiniai skirtumai

- Šešėlių eilutės yra Lighting puslapio pabaigoje, ne atskiroje kortelėje.
- Savi nustatymų failai, vienas griežtas formatas, seni failai neskaitomi.
- Share Settings turi vieną eksporto eilutę vietoje trijų.
- Meniu antraštė „PHOENIX CONTROL CENTER“, žurnalo žymė `[PhoenixCC]`.
- Kameros funkcija prijungiama `Awake()`, o ne `Register()` metu.
- Diagnostics puslapyje liko šešios šviesų eilutės.

## Nepatikrinta

Vaizdas žaidime, kadro laikas, šviesų buferio korekcija vaizdo plokštėje, meniu langas su žaidimo šriftu, iškarpinė.
