# Phoenix Ultra GI 0.3.1 – grafikos valdikliai

Paketas Phoenix-Refined-0.3.1.zip. ZIP ir abiejų jo failų SHA-256 pateikta SHA256SUMS.txt. Iki keitimų sukurta ir patikrinta ../Backup-Graphics-0.3.0.zip su 84 failais, įskaitant 0.3.0 paketą. Manifestas ../Backup-Graphics-0.3.0.sha256.

Uždarius žaidimą ZIP išskleisti į %LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\ . Pakeisti tik InferSSD.PhoenixReflections\1 failus. GI05-Test meniu atidaro NumPad /. Graphics atveria papildomas kategorijas.

## Pakeitimai

- Pašalinti Midtones ir Highlights RGB, Mean Free Path, Max Fog Distance, Vignette ir jo intensyvumas, Lens Distortion bei Grain Type. Neliko jų rašymo į kameros parametrus. Išliko grūdėtumo jungiklis, intensyvumas ir atsakas bei atspindžių blyksnių valdikliai. Pirmą kartą įkraunant be graphics-v2.cfg perskaitomas graphics-v1.cfg ir į naują failą perkeliami tik likę pasirinkimai. Originalas neliečiamas. Nežinomi ar netinkami įrašai sustabdo migraciją, klaida registruojama.
- Baltas trikampis rodo žaidimo reikšmę prieš šio modo korekciją. Užvedus pelę ant eilutės apačioje rodoma pradinė reikšmė. Rodyklė panaikina tik tos eilutės pasirinkimą. Oranžinis tekstas žymi pakeitimą. Santykinių stiprumo slankiklių 100 % reiškia visą kiekvieno šaltinio ar zondo pradinį stiprumą. Papildomo blyksnių minkštinimo 0 % palieka pradinį HDRP minRoughness. Zonų reikšmės imamos iš tuo metu sumaišyto kameros VolumeStack. Jei reikšmė už skalės ribų, žymeklis lieka skalės krašte. Atkūrimas panaikina pakeitimą be apvalinimo. Skydelio dydis išlaikytas, slankiklių takeliai sutrumpinti nuo 355 iki 306 loginių taškų rodyklėms sutalpinti.
- Colors skiltyje White Balance tebėra Temperature ir Tint. Išsaugota Shadows RGB, pridėtas Shadow brightness (HDRP shadows.w), Shadow zone start ir end. Zonų ribos apsaugotos nuo susikirtimo, paliekant bent vieno procentinio punkto tarpą. Ribojant reikšmę žurnale lyginti requestedUI ir applied.
- Shadows skiltyje ankstesnis Sun shadows valdo tik žaidimo saulės šešėlių stiprumą. Sun softness veikia tik aktyviai minkštų šešėlių saulei, esant High kryptinių šešėlių PCSS, kas kadrą atnaujinamiems šešėliams ir išjungtam spindulių sekimui. Diapazonas 25–200 % pradinio softnessScale. Nulis neleidžiamas dėl HDRP dalybos iš kampinio dydžio. Šešėlių kokybė nekeičiama.
- Contact shadows, Contact intensity ir Contact distance rodomi tik esant aktyviai HDRP kadro funkcijai, teigiamam ilgiui ir patvirtintam žaidėjo kameros priskirtų kaukių skaičiui. Micro shadows ir Micro opacity priklauso nuo saulės ir medžiagos aplinkos užstojimo duomenų. Efektas ant kai kurių paviršių gali būti nematomas.
- Bendro Shadow Distance nėra. HDRP LightLoopUpdateCullingParameters skaito maxShadowDistance prieš BeginCameraRendering, tad vėlesnis pakeitimas nesuderintų objektų atrankos ir renderinimo. Visų lempų šešėlių stiprumas ir minkštumas nekeičiami.

## Spot Lights ir patikros

0.3.0 Player.log užfiksuota 59 % užklausa 22 šviesoms (mėginys 0,001 → 0,00059), 0 % 17 šviesų (0,001 → 0) ir atkūrimas 23 iš 23. 18 prožektorių minkštinimo mėginys keitėsi tarp 0,0000461662 ir 0,0865305. Tai CPU ir komandų pateikimo duomenys. Shaderių šaltiniuose PhoenixUltraGI nerasta konkuruojančio _LightDatas perrašymo. Intensity, Softness, SoftnessPass, Capture, Highlights ir Controls failai sutampa su ankstesniais. Regresijos priežastis nepatvirtinta, algoritmai nekeisti.

Praėjo 7 testų rinkiniai, įskaitant 26 grafikos modelio patikras, 10 000 ribų derinių, santykinių slankiklių atkūrimą, 6 raiškų geometrijos modelį, HDRP DLL metaduomenų bei ZIP vientisumo patikras. Tai nėra gyvas GPU bandymas.

## Viena sesija

1. Užfiksuoti vaizdą, įjungti Direct specular bei Spotlight specular. Pirmiausia palikti Spot specular level 100 % ir palyginti softness 0 ir 100 %. Tada su nekintamu minkštumu palyginti stiprumą 100, 50 ir 0 %. Ties 0 % prožektoriaus blizgesio minkštinimo skirtumo nesitikėti.
2. Pakeisti du spalvos kanalus, rodykle atkurti vieną. Patikrinti trikampį kambaryje ir išėjus į lauką.
3. Palyginti tamsių tonų korekciją su Shadows valdikliais prie objekto krašto. Užrašyti, kurie valdikliai pasirodė. Player.log ieškoti [AstraReflections], assignedMasks, requestedUI, applied, readback, unavailable ir failed. Pabaigoje išbandyti Restore Game Defaults.
