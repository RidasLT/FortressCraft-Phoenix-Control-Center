# Phoenix Ultra GI 0.2.5 – bendras apšvietimo bandymas

Paketas Phoenix-Advanced-0.2.5.zip. SHA-256 pateikta SHA256SUMS.txt. Ankstesnė versija išsaugota ../Backup-Intensity-0.2.4.zip. Patikrintas joje esantis originalus ZIP. Žaidimui esant uždarytam išskleisti į %LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\ ir pakeisti tik InferSSD.PhoenixReflections\1 failus. Ankstesnės nuostatos skaitomos iš v4–v1, naujos rašomos į reflections-v5.cfg.

## Įrodymai ir ribos

Ankstesniame Player.log buvo 42 Point įrašai, 0 % užklausa, pritaikytas CPU pavyzdys 0 ir queued=True. Ankstesnis Floor intensity bandymas susieja taškus su bendru grindų atspindžiu. Tai neatskiria užfiksuotos šviečiančios geometrijos, specular, zondo vaizdo ir vėlesnio Bloom poveikio. Nėra konkretaus pikselio duomenų.

Peržiūrėta CLAUDE_HIGHLIGHT_CONTROLS-LT.md ir PhoenixCommon.hlsl PhxGiCompositeColour. GI kompozicija naudoja irradiance ir albedo, atskiro blyksnių valdiklio nerasta. Claude integracijai palikta Integration.Additional sąsaja. Vienoje kameroje neturi būti antro nepriklausomo _LightDatas perrašymo. Tiesioginio suderinimo su Claude nebuvo.

HDRP 17.2 HDGpuLightsBuilder.Jobs.cs ir SurfaceShading.hlsl atskiria specularDimmer, diffuseDimmer ir minRoughness. Point softness taiko tą pačią patikrintą spindulio ribą tik Point. Capture specular keičia tik Point ir Spot tiesioginį blizgesį zondo vaizde. Tai gali paveikti ir pageidaujamą tų šviesų blizgesį atspindėtuose objektuose. Nekeičiamas viso vaizdo stiprumas, medžiagos ar išsklaidyta šviesa. HDRP HDRenderPipeline.cs ir ProbeCameraCache leidžia tikrinti žaidėjo transformaciją, tikslų zondą, kamerą ir kadrą. Atskirai patikrintas žaidimo DLL tipas. Būtinos abi CustomPass fazės ir teigiami specularDimmer įrašai. Be jų slankiklis paslėptas. Paviršiaus medžiagų keitimas, bendras Direct specular procentas ir tolydus filtro stiprumas nepridėti. FrameSettings naudoja dvejetainį bitą, o nuosekliam visų šviesų ir aplinkos buferių valdymui reikėtų papildomo suderinimo.

## Viena GI05-Test sesija

1. NumPad / atidaro meniu. Užsirašyti pradines reikšmes. Pasirinkti pastovią kamerą ir tą patį baltą tašką. Floor intensity 100 %, Ground ir Direct specular įjungti. Palikti tą pačią Spotlight softness.
2. Patikrinti Diagnostics. Jei Capture specular matomas, išbandyti 100, 50, 0 ir grąžinti 100 %. Stebėti ir sienų atspindį. Reakcija parodys vietinių šviesų blizgesio indėlį zondo viduje.
3. Atskirai keisti Point ir Spot specular nuo 100 iki 0 ir grąžinti. Point softness išbandyti esant 100 % Point specular. Jei veikia tik šie slankikliai, atitinkamas indėlis yra žaidėjo kameroje.
4. Trumpai išjungti Direct specular, grąžinti, tada atskirai išjungti Ground ir grąžinti. Jei padeda tik Ground, lieka zondo turinio klausimas. Paslėptas Capture specular nėra neigiamas bandymo rezultatas.
5. Restore Game Defaults atkuria visų apšvietimo skilčių nuostatas. Player.log ieškoti [AstraReflections], floor=, priorPair, appliedCPU, queued, capture end ir unavailable. CPU reikšmės ir GPU komandų pateikimas nepatvirtina galutinio pikselio.

Šeši automatinių testų rinkiniai, šešių raiškų geometrijos modelis ir metadata.txt praėjo. Gyvai 0.2.5 netikrinta.
