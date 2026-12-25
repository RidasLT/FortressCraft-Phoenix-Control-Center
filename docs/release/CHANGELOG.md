# 0.1.0 · 2026-12-24 · testuojama

Pirmoji savarankiška versija. Iškelta iš bendros 0.3.17, naujų grafikos funkcijų nėra.

- Aštuonios kategorijos: Reflections, Spot Lights, Point Lights, Surface Lighting, Colors, Lighting, Atmosphere, Post Processing. Valdikliai, ribos, numatytosios reikšmės ir atstatymas tokie patys kaip 0.3.17.
- Penkios šešėlių eilutės (Sun shadows, Sun softness, Contact shadows, Contact intensity, Contact distance) perkeltos iš atskiros „Shadows“ kortelės į Lighting pabaigą.
- Pašalinta: Global Illumination, Eye Adaptation, Natural Vision, GI View, Live Tuning ir jų diagnostika. Jie yra atskirame mode Phoenix Global Illumination.
- Savas mod ID `InferSSD.PhoenixControlCenter`, nustatymų aplankas `PhoenixControlCenter` ir kodo žymė `PCC1-`. Senų versijų nustatymai ir `PUG1-…` kodai neskaitomi.
- Share Settings eksportuoja 48 šio modo nustatymus vienu kodu. GI ir Eye kodų eilučių nebėra.
- Kameros funkcija prijungiama anksčiau nei kituose moduose, todėl Phoenix Global Illumination visada mato Exposure comp. reikšmę.
