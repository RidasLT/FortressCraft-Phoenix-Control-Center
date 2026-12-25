# Phoenix Ultra GI 0.3.0 – grafikos bandymas

## Diegimas ir valdymas

Uždarius žaidimą išskleisti Phoenix-Graphics-0.3.0.zip į %LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\ . Pakeisti tik InferSSD.PhoenixReflections\1 failus. Versijos numeris rodomas modo pavadinime. ZIP, DLL ir mod.config SHA-256 yra SHA256SUMS.txt.

GI05-Test pasaulyje spausti NumPad / ir Graphics >. Grįžti per < Lighting & probes. Naujos nuostatos pradeda veikti pirmą kartą atidarius meniu. Oranžinė parametro antraštė žymi pasirinkimą arba pelės užvedimą. Paspaudus naujo parametro pavadinimą atkuriama visa jo efekto grupė. RGB parinkiklyje keičiami kanalai nuo 0 iki 255, spalvos juostelė rodo rezultatą. Režimų mygtukas perjungia kitą variantą. Restore Game Defaults atkuria ir ankstesnes atspindžių nuostatas. Nauji pasirinkimai saugomi atskirai PhoenixUltraGI\graphics-v1.cfg žaidimo persistentDataPath kataloge.

## Galimybės ir ribos

- Colors. Saturation, Contrast, Temperature ir Tint nuo −100 iki 100. Hue shift ±180°. Color filter, Shadows, Midtones ir Highlights RGB. Neliečiamas ketvirtasis tonų korekcijos komponentas. Parinkiklis skirtas įprastam RGB diapazonui. Nepakeisti HDR kanalai išsaugo ir reikšmes virš 1.
- Lighting. Exposure compensation ±5 EV, HDRP netiesioginės išsklaidytos šviesos daugiklis 0–200 %, ekrano erdvės AO 0–4 ir spindulys 0,25–5 m. Tik aktyviai RenderSettings.sun kryptinei HDRP šviesai leidžiama mažinti stiprumą ir šešėlių daugiklį 0–100 % bei rinktis RGB. Jei žaidimas nepriskiria saulės, pavaduojanti šviesa neparenkama. Saulės reikšmės bendros jos atvaizdavimo metu, todėl gali paveikti ir zondų vaizdą.
- Atmosphere. Aktyvaus rūko ir tūrinio rūko išjungimas bei grąžinimas, vidutinis laisvasis kelias 1–2000 m (mažesnis tankina rūką), maksimalus rūko atstumas 1–10000 m, pastovi spalva arba dangaus atspalvis pagal žaidimo režimą. Max fog distance veikia pirmiausia tolimą foną. Neaktyvaus tūrinio rūko buferiai nekuriami.
- Post Processing. Bloom ir slenkstis, Film Grain su 10 standartinių tipų ir atsaku, Motion Blur su judesio vektoriais, Chromatic Aberration, procedūrinė Vignette. Šiems penkiems efektams yra jungikliai ir intensyvumas. Lens Distortion ±100 %. Aktyvų Depth of Field galima išjungti ir grąžinti, fokusavimo atstumą keisti tik fizinės kameros Volume režimu. Tonemapping SDR režimu leidžia rinktis None, Neutral, ACES standartiniams režimams. Nekeisti specialūs LUT, HDR išvestis, kaukių režimas, ray-traced AO ir nestandartinės tekstūros.

## Vienas bandymas

1. Palyginti vaizdą prieš pakeitimus. Patikrinti atspindžių meniu, tempimą ir naujų skilčių slinkimą. Pakeisti kontrastą, spalvą ir ekspoziciją. Paspausti spalvos pavadinimą ir patikrinti, kad kontrastas liko.
2. Išeiti iš kambario į lauką ir grįžti. Patikrinti prieinamus saulės, AO ir rūko valdiklius. Neperrašyti parametrai turėtų sekti žaidimo zonas.
3. Prie ryškios šviesos patikrinti Bloom, kitus efektus išbandyti paeiliui. Motion Blur tikrinti judant. Uždaryti meniu, pakartotinai įėjus į pasaulį jį atverti ir patikrinti išsaugojimą. Galiausiai išbandyti Restore Game Defaults.
4. Player.log ieškoti [AstraReflections], requestedUI, applied, readback, unavailable, suspended, failed. GPU laikas yra paskutinis prieinamas kadro matavimas, ne vieno efekto kaina. Jei matavimas nepalaikomas, rodoma GPU timing unavailable.

## Patikrų pagrindas

HDRP 17.2.0 šaltinio paketas 01f8b51ba9fc ir žaidimo Unity.RenderPipelines.HighDefinition.Runtime.dll SHA-256 C25AAFFCC126FC9D3119E9E24338562A62BFCB4786D135B30CB15CEC0B527E00. DLL versijos laukas 0.0.0.0. Patikrinti TryCalculateFrameParameters ir TryCull IL. HDCamera.Update atnaujina kameros VolumeStack iki BeginCameraRendering. Pakeičiamos tik pasirinktos jau sumaišytos reikšmės. EndCameraRendering, konteksto pabaiga ir atjungimas atkuria ankstesnę būseną, jei jos neperėmė kitas kodas. Pasirinktos absoliučios reikšmės lieka fiksuotos iki jų atkūrimo. Bendri profiliai neredaguojami.

Septyni neprisijungus vykdyti testų rinkiniai, 20 naujų modelio patikrų, 6 raiškų geometrija, DLL metaduomenys ir archyvo vientisumas patikrinti. GPU rezultato, tikro meniu ir žaidimo zonų perėjimų ši versija dar nepatvirtino. Ankstesnės versijos kopija ir jos kontrolinės sumos saugomos AstraF11\Backup-Advanced-0.2.5.zip ir .sha256.
