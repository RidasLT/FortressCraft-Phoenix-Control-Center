# Phoenix Control Center 0.2.0 Public Edition · ataskaita

2026-12-25. Paketas paruoštas bandymui, bet **žaidime dar nepaleistas** ir nelaikomas stabiliu.

| Etapas | Būsena |
| --- | --- |
| A. Paleidimas be meniu, Mod Enabled | PASS OFFLINE |
| B. Meniu: vaikščiojimas, kategorija, slinktis, Alt+Tab | PASS OFFLINE |
| C. Vieša versija be Diagnostics | PASS OFFLINE |
| D. Suderinamumas su Phoenix Global Illumination 0.1.5 | PASS OFFLINE ekspozicijos kodui ir savybių nuosavybei. Abu meniu kartu žaidime: NOT TESTED |
| D. Bandymas žaidime | NOT TESTED |
| D. Sparta | Uždarius meniu nėra paieškų ir atminties išskyrimo (modeliuota). GPU: NOT TESTED |
| E. Paketas ir auditas | PASS OFFLINE |
| E. Aprašymas | Paruoštas, laukia patvirtinimo |
| E. Viršelis ir nuotraukos | BLOCKED: nėra patvirtinto viršelio ir nuotraukų |

**Defekto priežastis:** modas pradėdavo veikti tik atidarius meniu (`activated` faile `src/Mod.cs`). Tai patvirtino jūsų 0.1.0 žurnalai ir krintantis testas. Dabar darbą pradeda išsaugotas nustatymas, kai žaidėjas ir kamera paruošti.

Pakeitimai yra `CHANGELOG.md`, bandymo žingsniai ir ribos `STATUS.md`.
