# Phoenix Control Center 0.2.1 · atspindžių blyksniai

**Paruošta vietiniam bandymui. STOP prieš diegimą.** Atskiras AstraF11/Highlights katalogas. Ankstesnio Extra Compact paketo SHA-256 įrašai nepakito. Tas pats InferSSD.PhoenixReflections ID, kartu su ankstesne versija nediegti.

## Ką rodo duomenys

Savininkas matė, kad sumažinus Floor intensity dingsta balti taškai ir silpnėja norimi sienų bei šviestuvų atvaizdai. Ankstesnis ../ControlCenter/extra-compact/live-01/post/Player.log, 735–737 eilutės, rodo abiejų zondų daugiklius 0,01. Toje sesijoje SSR buvo išjungtas per Volume (529 eilutė). Tai patvirtina plokščiųjų atspindžių įtaką. Vis dar galimi šaltiniai – šviesos šaltinio blizgesys, šviečiantis objektas zondo vaizde, paviršiaus reakcija ar Bloom sustiprinta ryški vieta. Atskiro šaltinio iš bendro daugiklio ir žurnalo nustatyti negalima.

## Nauji sąlyginiai jungikliai

- **Spotlight specular**. Pradinis ON palieka žaidimo reikšmes. OFF laikinai nustato HDAdditionalLightData.affectSpecular=false aktyviems realaus laiko arba mišriems LightType.Spot su aktyvia HDRP speculiarine dedamąja. Tikrinama prieš kiekvieną žaidėjo renderinimo kontekstą. Atkuriama jam pasibaigus, taip pat numatyta atsarginė patikra kitame LateUpdate ir išjungus modą. Poveikis apima tiesioginį vaizdą bei tame kontekste skaičiuojamus atspindžius. Šviečiančių objektų atvaizdų ir kitų tipų lempų tiesiogiai nekeičia. Kandidatai atnaujinami maždaug kas sekundę. Trumpalaikiai arba naujai pernaudoti prožektoriai gali būti aptikti vėliau. Kaina ir matomas poveikis žaidime nematuoti.
- **Floor roughness filter**. ON įjungia ProbeSettings.roughReflections tik aktyviems realaus laiko grindų zondams, kuriems filtravimas iš pradžių išjungtas. Iškviečiamas RequestRenderNextUpdate. Kai filtravimas jau įjungtas visuose zonduose, eilutė slepiama. Tai HDRP GGX filtravimas pagal esamą šiurkštumą, ne medžiagos redagavimas. Atspindžio intensyvumo nekeičia, bet gali sušvelninti ir objektų kontūrus. Ant labai lygaus paviršiaus skirtumas gali būti menkas. Galima papildoma GPU apkrova.

Nesant tinkamų taikinių eilutės slepiamos. Papildomos eilutės pasiekiamos slenkant. 4K skydelis su trimis įprastomis eilutėmis išlieka apie 859 × 507 px. NumPad /, pradinis išdėstymas, esami valdikliai ir grąžinimas išlaikyti. Nustatymai skaitomi iš reflections-v2.cfg, jo nesant naudojamas reflections-v1.cfg. Rašoma tik į v2 failą po pakeitimo. Nauji pasirinkimai pradedami taikyti po pirmo meniu atvėrimo. Žurnalas rodo prožektorių skaičių ir pritaikymą pasikeitus jų skaičiui, zondų reikšmes, kameros Bloom būseną. Tai būsenų diagnostika, ne pikselių matavimas.

## Vietinių bibliotekų patikra

Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2.0 pagal projekto versijų įrašus. Mono.Cecil 0.11.5 statinė IL analizė.
- Assembly-CSharp SHA-256 8BFB8D05EEDBAC32748D5A920D041D3823595D2B34FCB74EE8523983924A976E. ElectricLightEntity.UnityUpdate keičia Light.type. PointLightPool.Configure kopijuoja HDRP duomenis, todėl ilgalaikiai įrašai šviesos objektuose rizikingi.
- HDRP Runtime SHA-256 C25AAFFCC126FC9D3119E9E24338562A62BFCB4786D135B30CB15CEC0B527E00. HDRenderPipeline.Render IL_0040, 04ed, 0647 apima BeginContextRendering, ExecuteRenderRequest ir EndContextRendering. HDAdditionalLightData.set_affectSpecular atnaujina HDLightRenderData, CreateGpuLightDataJob.ConvertLightToGPUFormat IL_046f–0487 skaičiuoja specularDimmer. FrameSettings.get_specularGlobalDimmer iš 38 bito gauna tik 0 arba 1. Atskiro patikimo 0–100 % valdymo nerasta.
- HDRenderPipeline.GetEnvLightData IL_0149 ir 02c3 naudoja roughReflections. IBLFilterGGX.FilterPlanarTexture IL_002c–0034 lygiame režime baigia darbą nukopijavęs pagrindinį lygį. HDAdditionalLightData.maxSmoothness saugomas lauke, kurio ryšys su šio kelio GPU duomenimis nepatvirtintas. Saugus atskiras grindų medžiagos parametras neidentifikuotas.
- Atskiro tik atspindžių Bloom ir tik zondo vaizdo prožektorių intensyvumo valdiklio nepatvirtinta. Neįtraukta bendra ekspozicija, ryškumas, viso kadro Bloom ar intensyvumo pakaitalai.

## Patikros ir būsimas palyginimas

Build.ps1 – Release kompiliavimas, ankstesnės 17 ir 26 patikros, 23 naujos patikros su imitacijomis, išdėstymo skaičiavimai ir abiejų ZIP įrašų SHA-256. Žr. Test.txt, FoundationTests.txt, HighlightTests.txt, layout.txt ir SHA256SUMS.txt. 0.2.1 gyvai nebandyta.

Tik po atskiro leidimo GI05-Test palikti Ground ON, Floor intensity 100 %, Direct specular ON. Stebėti tą patį grindų tašką ir sienos atvaizdą. Jei rodoma, išjungti tik Spotlight specular. Grąžinti ON. Jei yra filtro eilutė, įjungti tik ją. Atskirai palyginti ankstesnį Direct specular OFF. Pabaigoje Restore Game Defaults. Jei kinta tik taškai, užrašyti veiksmingą jungiklį. Jei jie išlieka, tai nesuteikia pagrindo keisti viso vaizdo ryškumo.
