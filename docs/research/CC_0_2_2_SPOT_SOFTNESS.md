# Spotlight Highlight Softness 0.2.2 · 2026-12-22

**Paruošta vietiniam bandymui. STOP prieš diegimą.** Atskiras AstraF11/Softness katalogas. Tas pats InferSSD.PhoenixReflections ID. ZIP viduje yra tik mod.config ir plugin_InferSSD.PhoenixReflections.dll. Claude failai, žaidimo katalogas ir pasauliai neliesti.

## Ką daro slankiklis

Numatytoji 0 % reikšmė palieka žaidimo šviesų duomenis. 1–100 % kelia tik žaidėjo kameros tiesioginio prožektorių blizgesio minimalaus šiurkštumo ribą. Pagal HDRP formulę pasirinktos viršutinės ribos ekvivalentinis spindulys yra 0,5. Didesnių šaltinių nekeičiame. Tai nėra intensyvumo procentas. Abu specular OFF turi pirmenybę. Projektoriai, kitos šviesos, kitų kamerų ir zondų vaizdai nekeičiami. Jeigu balti taškai matomi tik zondo užfiksuotame vaizde, šis slankiklis gali jų nepaveikti.

Meniu išlieka Extra Compact. Nauja eilutė pasiekiama slenkant, tik kai praeina HDRP patikros, įvyksta abi kameros procedūros ir aptinkamas tinkamas Spot. Nustatymai saugomi reflections-v3.cfg, ankstesni v2 ir v1 skaitomi kaip atsarginiai. Restore Game Defaults grąžina 0 %. IHighlightIntensityBackend ir HighlightIntegration skirti būsimam Claude adapteriui. Intensyvumo slankiklių be veikiančio tiekėjo nėra. Prieš integraciją būtina suderinti GPU šviesų buferio naudojimą.

## Sprendimo pagrindas

Perskaityta docs/research/CLAUDE_HIGHLIGHT_CONTROLS-LT.md. Patikrinta vietinė HDRP 17.2.0 šaltinio kopija ir žaidimo Runtime DLL C25AAFFC…7E00. HDGpuLightsBuilder.Jobs.cs 255–259 ir 295–298 eilutėse shapeRadius lemia ir size.x, ir minRoughness. PunctualLightCommon.hlsl 9–16 ir 63, LightEvaluation.hlsl 458–484 bei SurfaceShading.hlsl 190–237 rodo, kad dydis veikia ir bendrą šviesos slopimą. HDGpuLightsBuilder.LightLoop.cs 913 eilutėje PCSS naudoja shapeRadius × softnessScale. Todėl šių reikšmių nekeičiu. Jų pavyzdys registruojamas diagnostikai.

Prieš piešimą naudojama atskira, pagal SHA-256 ir LightData struktūrą patikrinta kopija. Joje koreguojamas tik minRoughness laukas. AfterPostProcess grąžina HDRP šviesų buferio susiejimą. Praleidus porinį iškvietimą numatytas atsarginis atkūrimas ir valdiklio išjungimas. Pradiniai HDRP šviesos objektai ir buferio turinys lieka žaidimo nuosavybė. Žurnalo appliedCPU ir queued reiškia parengtą CPU reikšmę ir pateiktą komandą. GPU perskaitymo ar matomo efekto jie neįrodo.

## Patikros

- Release 0.2.2.0, 0 klaidų ir 0 įspėjimų. Test.txt 17, FoundationTests.txt 26, HighlightTests.txt 23, SoftnessTests.txt 32. Iš viso 98. Minkštumo patikros atliktos prieš tęsiant užduotį, išsaugota tik jų rezultato santrauka. Imitacijos tikrino ribas, OFF pirmenybę, saugojimą, atkūrimą, nesusijusių baitų išlaikymą ir būsimos sąsajos veikimą.
- Ankstesnė tests/layout.py simuliacija praėjo. Atitinkami 4K matmenys apie 859 × 507 px be SSR arba 859 × 592 px su SSR. Matomumas ir tikras pelės veikimas nebandyti.
- metadata.txt patvirtina 224 baitų įrašą ir poslinkius 48, 152, 176, 200. ZIP patikrintas palyginus abi išpakuotas įrašų srauto SHA-256 sumas su stage. Žr. SHA256SUMS.txt ir SOURCE-SHA256.txt.
- Šioje versijoje nepatikrintas tikras HDRP privačių laukų nuskaitymas vykdymo metu, GPU susiejimas ir atkūrimas, grindų šešėliuoklio reakcija, kadrų kaina bei vizualinis šešėlių ir atspindžių stabilumas. Žaidimas ir Unity Editor nepaleisti.
