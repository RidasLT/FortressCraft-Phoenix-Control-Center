# 0.1.0 · TESTUOJAMA · žaidime nepatikrinta

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12.

**Bazinė versija:** bendra 0.3.17.

## Patikrinta be žaidimo

| Patikra | Rezultatas |
| --- | --- |
| DLL surinkimas | 0 įspėjimų, 0 klaidų |
| Dešimt šviesų ir nustatymų rinkinių iš 0.3.17 | be klaidų |
| Visi grafikos nustatymai palyginti su 0.3.17 | 890 kadrų, 0 skirtumų |
| Modo paleidimas, NUM /, išsaugojimas, atstatymas, išjungimas | 41, be klaidų |
| Share Settings, modų įkroviklio konfigūracija, meniu sudėtis, DLL priklausomybės | 67, be klaidų |
| Kartu su Phoenix Global Illumination 0.1.0 | 9, be klaidų. 60 nustatymų rinkinių abiem įkėlimo tvarkomis sutampa su 0.3.17 |
| Meniu tekstų pločiai ir lango matmenys | 356, be klaidų (Arial ir Segoe UI, žaidimo šriftas gali skirtis) |

Išsamiau: `extra/REGRESSION.md`.

## Gyvai

Šis paketas žaidime nepaleistas. Vaizdas, sparta, meniu išvaizda, iškarpinė ir šviesų korekcija vaizdo plokštėje nepatvirtinti.

## Diegimas

1. Uždarykite žaidimą.
2. Pašalinkite arba išjunkite `InferSSD.PhoenixReflections`, bet kurią versiją. Tai ir Workshop modas „Advanced Graphics Control Center“ (0.3.3): jo prenumeratą sustabdykite arba modą išjunkite. Jame tie patys valdikliai ir tas pats klavišas, todėl efektai veiktų dvigubai.
3. Išskleiskite ZIP į `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\`. Turi atsirasti `Mods\InferSSD.PhoenixControlCenter\1\mod.config`. `InferSSD.PhoenixGlobalIllumination` aplankas lieka šalia.
4. Paleiskite žaidimą, įjunkite modą ir patvirtinkite žaidimo įspėjimą dėl įskiepio.
5. Pasaulyje spauskite **NUM /**. `Graphics >` atveria Colors, Lighting, Atmosphere ir Post Processing.

**Grįžimas:** uždarykite žaidimą ir ištrinkite `InferSSD.PhoenixControlCenter` aplanką. Kiti modai ir jų nustatymai lieka nepaliesti.

## Bandymas žaidime

Tik šis modas (GI modas išjungtas):

1. Žurnale turi būti eilutė `[PhoenixCC] Phoenix Control Center 0.1.0 registered`, ir neturi būti klaidų su `PhoenixCC`.
2. NUM / ir Esc uždaro meniu. Tekstai telpa. Lighting puslapis slenka iki šešėlių eilučių.
3. Kiekvienoje kategorijoje pakeiskite po vieną valdiklį ir atstatykite rodykle arba jungikliu. Vaizdas turi grįžti.
4. Išsaugojimas: pakeiskite Saturation ir Exposure comp., išeikite iš pasaulio, grįžkite ir vieną kartą atidarykite meniu. Reikšmės turi grįžti.
5. Share Settings: Copy, pakeiskite kelis nustatymus, Paste, Validate, Preview, Apply, tada Undo Last Import.

Kartu su Phoenix Global Illumination:

6. Įjunkite abu modus. NUM / atidaro šį meniu, NUM * atidaro GI meniu. Vienu metu atsidaro tik vienas.
7. GI meniu įjunkite GI, Eye Adaptation ir Natural Vision. Šiame meniu nustatykite Exposure comp. +5 EV ir Saturation. Įeikite į tamsą, palaukite 10 s, grįžkite į šviesą. Tamsa neturi staiga pašviesėti ar mirgėti. Vaizdas turi atitikti 0.3.17 su tais pačiais nustatymais.
8. Restore Game Defaults šiame meniu: GI meniu reikšmės turi likti. Tada nustatykite kelias reikšmes iš naujo ir paspauskite Restore Game Defaults GI meniu: šio meniu reikšmės turi likti.
9. Pabandykite abu modus surikiuoti priešinga tvarka, jei žaidimas tai leidžia. Rezultatas turi būti toks pat.

## Žinomos ribos

- **Išsaugoti nustatymai pradeda veikti tik pirmą kartą atidarius meniu po kiekvieno pasaulio įkėlimo.** Taip buvo ir 0.3.17. Kol neištaisyta, įėję į pasaulį du kartus paspauskite NUM /.
- Eilutė matoma tik tada, kai žaidimas tą efektą tuo metu naudoja.
- Po žaidimo atnaujinimo, kuris pakeis HDRP biblioteką, taškinių ir prožektorių šviesų slankikliai bus paslėpti, kol jie bus patikrinti iš naujo.
