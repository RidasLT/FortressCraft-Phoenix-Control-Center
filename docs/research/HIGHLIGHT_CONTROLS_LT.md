# Tolygūs blyksnių valdikliai · Claude tyrimas · 2026-12-22

**Tik tyrimas. STOP.** Nieko nekompiliuota, nediegta, žaidimas nepaleistas. Astros AstraF11/Highlights failai nekeisti.

**Įrodymų lygis:** HDRP 17.2.0 šaltinio peržiūra. Paketas `tools/PhoenixShaderBuilder/BuilderProject/Library/PackageCache/com.unity.render-pipelines.high-definition@01f8b51ba9fc`. T0-B įraše pažymėta, kad šio paketo priesaga sutampa su žaidimo. Gyvai nepatikrinta niekas. Astros IL analizė (HDRP Runtime `C25AAFFC…7E00`) sutampa su šaltiniu dėl `specularDimmer` ir `roughReflections`.

## Pagrindinės išvados iš šaltinio

1. **Vietinio tolygaus specular valdiklio nėra.** Astros išvada patvirtinta.
   - `FrameSettings.specularGlobalDimmer` yra tik 0 arba 1 (`FrameSettings.cs:596`). Šis bitas nieko kito nevaldo.
   - Šviesos specular daugiklis skaičiuojamas taip: `specularDimmer = fade × (affectSpecular ? lightDimmer × globalDimmer : 0)` (`HDGpuLightsBuilder.Jobs.cs:270`, kryptinei šviesai `:577`).
   - Atskiro specular daugiklio vienai šviesai nėra. `lightDimmer` keičia ir difuzinę šviesą.
2. **`maxSmoothness` HDRP 17.2 versijoje neveikia.** Reikšmė tik kopijuojama (`HDAdditionalLightData.cs:2904`). Vietoje jos `minRoughness` gaunamas iš `shapeRadius` (`HDGpuLightsBuilder.Jobs.cs:296–298`). Tai atsako į Astros atvirą klausimą.
3. **`minRoughness` taikomas tik tiesioginei šviesai.** `ClampRoughness` kviečiamas tik taškinių ir kryptinių šviesų kelyje (`SurfaceShading.hlsl:130, 234`). Lit (`Lit.hlsl:1178`) keičia tik `roughnessT/B/coat`. Difuzija ir aplinkos atspindžiai nekinta.
4. **Planarinis atspindys turi slankųjį daugiklį.** Šešėliuoklis skaičiuoja `mip = PerceptualRoughnessToMipmapLevel(r) × lightData.roughReflections` (`LightEvaluation.hlsl:825`). CPU ten įrašo tik 1 arba 0 (`LightLoop.cs:992`). Kai filtras išjungtas, kopijuojamas tik mip 0 (`IBLFilterGGX.cs`, `smoothPlanarReflection`).
5. **Kur galima įsiterpti.** Kiekvienai atvaizdavimo užklausai HDRP atlieka tris žingsnius:
   - `PrepareLightsForGPU` tiesiogiai iškviečia `GraphicsBuffer.SetData` buferiams `_LightDatas`, `_DirectionalLightDatas` ir `_EnvLightDatas` (`LightLoop.cs:1949–1951`, `HDRenderPipeline.cs:2792`);
   - vykdo render graph, kurio pradžioje yra `CustomPassInjectionPoint.BeforeRendering` (`HDRenderPipeline.Prepass.cs:316`);
   - iškviečia `Submit()`.

   BeforeRendering pass'as mato jau įkeltus šios užklausos buferius. Kita užklausa juos perrašo, todėl atkurti nieko nereikia.

## Du techniniai keliai

**Kelias A · GPU šviesų buferio korekcija (tikras intensyvumas 0–100 %)**
- `CustomPassVolume` (global, BeforeRendering) paleidžia vieną mažą compute kernel'į.
  - Jis įtraukia HDRP `LightDefinition.cs.hlsl`, kad struktūra sutaptų tiksliai.
  - Kernel'is rašo tik vieną lauką: jei `specularDimmer > 0`, tada `specularDimmer = lightDimmer × f`.
  - Formulė idempotentiška: kartotinis vykdymas tos pačios užklausos metu rezultato nekeičia.
  - Žaidimo arba Astros OFF (0) visada turi pirmenybę.
- Buferiai ir skaičiai gaunami per refleksiją: `m_LightLoopLightData` ir `m_GpuLightsBuilder.lightsCount/directionalLightCount`. Taip pat reikia env skaičiaus.
- Apsaugos, kurių nepavykus valdiklis paslepiamas, o žaidimo reikšmės paliekamos:
  - prisegtas HDRP SHA;
  - `GraphicsBuffer.stride == Marshal.SizeOf(LightData)`.
- Šviesos lieka nepakeistos. Pool'o rizikos nėra.

**Kelias B · `shapeRadius` „blyksnio minkštumas“ (tik C#)**
- `beginContextRendering` metu `shapeRadius` padidinamas aktyviems spot'ams, o `endContextRendering` metu atkuriama originali reikšmė. Tai tas pats modelis, kurį Astra taiko `affectSpecular`.
- Tikslinis `maxSmoothness` m paverčiamas spinduliu: `r = sqrt(1.1725/(m+0.15) − 1.01) − 0.1`. Ribos: m=0 atitinka r≈2,51, o r=0,025 atitinka m≈0,993.
- PCSS minkštumas priklauso nuo `shapeRadius × softnessScale` (`HDGpuLightsBuilder.LightLoop.cs:913`). Kad šešėliai nekistų, `softnessScale` nustatomas į `orig × r0/r`.
- Tai fizikiškai pagrįstas didesnis šviesos šaltinis. GGX skiltis platėja, smailė stipriai krenta, o bendra energija beveik nekinta.
- Grubių paviršių šis būdas nekeičia, nes clamp tik didina šiurkštumą. Jis tramdo būtent baltus taškus ant lygių grindų.

## Ataskaita pagal funkciją

| Funkcija | Tolygiai 0–100 %? | Metodas | Apribojimai ir kaina | ON/OFF |
|---|---|---|---|---|
| **Direct Specular Intensity** | **Taip**, tik kelias A | `_LightDatas` ir `_DirectionalLightDatas`: `specularDimmer = lightDimmer × f` | Reikia compute bundle (Claude backend, naujas SHA pin). UAV priėmimas HDRP Structured buferiui nepatikrintas. Planaro užfiksavime veikia tik jei probe frame settings turi CustomPass (numatytuose yra, Phoenix asset nepatikrintas). RT `_WorldLightDatas` neliečiamas. GPU: 1–2 dispatch po ≤ kelis šimtus gijų per užklausą, mikrosekundės. CPU: talpinami refleksijos accessor'iai. | **Palikti.** Kameros frame-setting bitas yra patikrintas ir veikia. OFF turi pirmenybę prieš slankiklį. |
| **Spotlight Specular Intensity** | **Taip** | A: tas pats kernel'is, dauginama iš `f_spot`, kai `lightType == SPOT` arba `PROJECTOR_PYRAMID`. Papildomai B: atskiras „Spotlight highlight softness“ slankiklis. | A kaip aukščiau. B: be bundle, ~2 property įrašai kiekvienam spot'ui per kontekstą (`UpdateAllLightValues`, pigu). B tinka tik HDRP Lit ar ShaderGraph Lit šešėliuokliams. Phoenix grindų šešėliuoklis ir originalūs `shapeRadius` nepatikrinti. B keičia formą, ne intensyvumą. | **Palikti.** 0.2.1 gyvai nebandyta. OFF lieka kaip patikimas 0 % ir atsarginis variantas. |
| **Floor Roughness Filter strength** | **Iš dalies**, tik kelias A, kai filtras ON | `_EnvLightDatas`: planariniams įrašams (`envIndex < 0`) su `roughReflections > 0` įrašyti `roughReflections = s` | GGX filtravimo kaina išlieka net esant s=0. Ant labai lygių grindų (mip≈0) poveikis menkas. Suvokiamas blur netiesinis. Vietinio CPU kelio nėra. Medžiagos keitimas atmestas. | **Palikti.** OFF yra vienintelis būdas išvengti filtravimo kainos. Slankiklį rodyti tik esant ON. |

## Rekomendacijos Astrai

1. **Pirmiausia B** (Astros Highlights modulyje, tik C#):
   - naujas slankiklis „Spotlight highlight softness“, numatytoji reikšmė 0 % = žaidimo `shapeRadius`;
   - tas pats Begin/End scope ir `Spot()` filtras;
   - log'inti originalų `shapeRadius` ir `softnessScale`.

   Tai tiesiausiai sprendžia baltų taškų problemą be ryškumo keitimo.
2. **Po to A** (Claude backend, Astra tik UI):
   - backend teikia `SpecularScale(all, spot)` ir `RoughStrength`;
   - per `Integration` arba atskirą adapterį, be renderinimo išteklių UI pusėje.
3. **Kas lieka nepakitę:**
   - Visi esami ON/OFF valdikliai, „Floor intensity“ ir „Restore Game Defaults“.
   - Prioritetai: OFF > slankiklis > žaidimas.
   - Nustatymų failo formatas plečiamas tik nauja versija, kaip v1 → v2.
4. **Kas netinka:** ekspozicija, Bloom, `lightDimmer`, šviesų dubliavimas (dviguba kaina ir šešėlių nuotėkis), medžiagų ar `maxSmoothness` keitimas (neveikia).

## Neatsakyta ir tikrinama tik su atskiru leidimu

- Phoenix grindų ir sienų šešėliuoklis (Lit / ShaderGraph / custom) ir deferred ar forward kelias.
- Originalios spot `shapeRadius` ir `softnessScale` reikšmės.
- Ar HDRP Structured `GraphicsBuffer` priima UAV D3D11 ir D3D12. Tikrinti readback'u.
- Ar CustomPass vykdomas planarinio zondo užfiksavime.
- Matomas poveikis ir kaina gyvai.
