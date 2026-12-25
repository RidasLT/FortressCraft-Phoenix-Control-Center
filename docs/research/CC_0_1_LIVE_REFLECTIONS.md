# Reflections 0.1.0 · GI05-Test · 2026-12-22

Vienas savininko paleistas FortressCraftPhoenix procesas 2936. Pradžia 15:38:24 UTC, po uždarymo 15:42:51 patikrintas ir pašalintas diegimas. Vienas LocalHost pasaulis GI05-Test, sėkla 342492, ID c0b23456130d4e9fab8568998622a0bc. Argumento nereikia. Pasaulį ribojo savininko pasirinkimas, pačiame 0.1.0 nėra GUID apribojimo.

## Žurnalo rezultatai

- package.txt ir installed.csv patvirtina priimto ZIP, DLL, mod.config bei išarchyvuotų įrašų SHA-256. Claude 0.6.5 įdiegta kopija prieš bandymą perkelta už Mods ribų, jos trys failai nepakitę. Reflections registruotas vieną kartą, GI registracijų 0.
- post/Player.log 249 eilutėje matomas GI05-Test. Meniu atvertas tris kartus. PlanarBaseReflectionProbe ir IntroPlanar pradiniai svoriai bei daugikliai 1. Abiejų svoris tris kartus pakeistas 1 → 0 → 1. Abu daugikliai pasiekė 1, 0,5 ir 0. DirectSpecularLighting 9 kartus išjungtas ir grąžintas, patvirtinta pagal kameros directSpecular=False/True.
- SSR frame=True, volume=False, effectiveGate=False. Perrašymas ir grąžinimas neprieinami šiai scenai. Matuotos valdymo reikšmės, vaizdo pikselių analizės nebuvo.
- 1161 įskiepio įrašas. 752 requested arba restore ir applied poros be neatitikimų. Review.ps1, events.txt ir review.txt saugo metodą bei rezultatus.
- Paskutinis intensyvumas 1 %. post/Player.log 1796–1805 eilutėse po meniu užvėrimo ir Leaving world abiem zondams restore=1 applied=1. Tai automatinis grąžinimas. Atskiro Restore Game Defaults paspaudimo žurnale nėra. Tiesioginis uždarymas neišėjus į meniu atskirai netestuotas.
- Šios sesijos žurnale 0 eilučių su Exception:. Aptikta 7 „Segment visibility sanity mismatch“ ir 8 „Error, Segment“ eilutės. Abiejų tipų įrašai pasitaikė ir prieš bandymą. Ryšys su Reflections nenustatytas.

## Apsaugotos būsenos patikra

- pre/hashes.csv, post/hashes.csv ir protected.txt pateikia SHA-256 palyginimą. Assembly-CSharp.dll, HDRP Runtime, Workshop patvirtinimai nepakito. settings.ini įrašų tvarka pakito, surikiavus visos eilutės identiškos. targetframerate=60, autobalanceframerate=true. Abiejuose meniu žurnaluose 3840 × 2160, targetFrameRate=65 ir pagrindinės kameros allowDynamicResolution=True. Faktinis FPS ir DRS mastelis žaidžiant nematuoti.
- Žaidimui patvirtinus Reflections, ModSecurityConfirmations.txt pasipildė tik šiuo ID. Tai patikrinta atmintyje pašalinus naują įrašą ir palyginus ankstesnį SHA-256. GI05-Test modsettings.xml dabar nurodo tik InferSSD.PhoenixReflections. Pasikeitė jo CRC ir world.dat, pasaulio vardas, sėkla bei ID išliko. Steam localconfig.vdf maiša taip pat pasikeitė, turinio skirtumas nenustatytas. Šių failų agentas neredagavo ir neatkūrė.
- Nei GI, nei Reflections nebeliko Mods. Vietinės kopijos saugomos %LOCALAPPDATA%\ProjectorGames\AstraF11-20261222-01. Kito bandymo nepradėta. Prieš kitą GI05-Test atidarymą atkreipti dėmesį į išlikusį pašalinto modo pasirinkimą.

## Savininko vertinimas ir išvada

Savininkas matė, kad mažinant Floor intensity mažėjo grindų atspindžiai. Taigi šioje scenoje patvirtintas plokščiųjų grindų zondų indėlis. Abu zondai valdyti kartu, atskiras jų indėlis ir kiti šviesos šaltiniai neišskirti. Į bendrą klausimą dėl 4K įskaitomumo, pelės izoliacijos ir Restore bandymo atsakyta „Taip“. Pelės ir 4K vertinimas remiasi savininko stebėjimu. Nors savininkas nurodė bandęs Restore, atskiro vykdymo žurnale nėra, todėl mygtuko veikimas nepatvirtintas.

**Verdiktas – dalinis patvirtinimas.** Grindų intensyvumo poveikis ir automatinis atkūrimas patvirtinti. STOP.
