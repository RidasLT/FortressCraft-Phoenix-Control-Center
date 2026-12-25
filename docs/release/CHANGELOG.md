# 0.2.1 Public Edition · 2026-12-25 · stabili

Skubus 0.2.0 pataisymas. Valdikliai, jų ribos, nustatymų failai ir `PCC1-…` kodai nepakeisti.

**Pataisyta**

- Reflections kategorija nebemirga, paspaudimai ir slankikliai nebenutrūksta. Žaidimas grindų atspindį perpiešia ne kas kadrą, o kas 1–4 kadrus. Modas po dviejų kadrų be atvaizdo laikė, kad jo nebėra, ir Capture specular eilutę tai slėpė, tai vėl rodė.
- Capture specular dabar veikia ir tada, kai grindys perpiešiamos kas 3 ar 4 kadrus. Anksčiau jo reikšmė tuo metu nebuvo taikoma.
- Reflections kategorija niekada nebūna tuščia. Visos penkios eilutės lieka vietoje. Kai kuri nors neveikia, meniu parašo kodėl, o jos reikšmės spalva pilka.
- Ground reflections, Floor intensity, Floor roughness filter ir Capture specular galima nustatyti ir toli nuo bazės. Reikšmė išsaugoma ir pritaikoma, kai grindys vėl atsiranda.
- Meniu šiose eilutėse rodo išsaugotą reikšmę, todėl laikina žaidimo reikšmė nebegali jos perrašyti. Floor roughness filter nebeišsijungia visam laikui, jei žaidimas jį pakeičia.
- Reikšmės, kurias žaidimas atėmė vienoje vietoje, vėl bandomos pritaikyti prie kitų grindų, ne tik pakeitus pasaulį.

**Steam Workshop:** pakeičia „Advanced Graphics Control Center“ 0.3.3 tame pačiame puslapyje. DLL tas pats kaip šiame ZIP, `mod.config` skiriasi tik aprašymu, pastaba apie pakeitimą, matomumu (Public) ir žymomis (Graphics, Interface). Senojo modo nustatymai neperkeliami.

**Pakeisti testai:** naujas `tests/MenuTests` su tikru meniu langu. Trijuose šviesų rinkiniuose patikros, kurios reikalavo paslėptų Reflections eilučių arba prarasto filtro nustatymo, dabar reikalauja matomos eilutės su paaiškinimu ir išsaugotos reikšmės. 0.3.17 palyginimo failai nepakeisti.
