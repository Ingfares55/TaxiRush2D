# SWE 305 — Group Assignment 2: 2D Game Development
## Group Report Template — *Taxi Rush 2D*

> **Formatting Rules (Appendix 2 — 8% Group Mark):**
> - Export final report as **PDF** (`15–25 pages` recommended; **max 30 pages** excluding Cover Page, TOC, References, and Appendices).
> - Screenshots, level maps, and clear explanations are valued more than length.
> - **Do NOT paste long source code.** Use short snippets (~15 lines or fewer) only when explaining a key feature.
> - Attach **Appendices A, B, and C (Marking Rubrics)** at the end.

---

## Cover Page
- **University:** Xiamen University Malaysia
- **Course Code & Name:** SWE 305 — Game Design and Development
- **Lecturer:** Nurul Amera binti Muhamad Nazmi
- **Academic Session:** 202609
- **Assessment Title:** Group Assignment 2: 2D Game Development
- **Group Name:** `[Insert Group Name]`
- **Game Title:** Taxi Rush 2D
- **Submission Date:** 18 December 2026

| No. | Full Name | Student ID | Role |
| :---: | :--- | :--- | :--- |
| 1 | Mohamed Ishak Sakkej | SWE2409143 | Group Leader — UI, Scene Flow, Save/Minimap & Build Lead |
| 2 | Yasmine Ben Daoud | `[ID]` | Player Taxi Mechanics & Level 1 Designer |
| 3 | Fares Maalej | `[ID]` | Passenger Mission Loop, Scoring & Level 2 Designer |
| 4 | Ahmed Romdhane | `[ID]` | Traffic & Patrol AI & Level 3 Designer |
| 5 | Fares Sellami | `[ID]` | Visual Style, Pickups/Hazards, Audio & QA Lead |

---

## 1. Game Overview *(Owner: Mohamed Ishak Sakkej)*
- **1.1 Title & Genre:** Taxi Rush 2D — 2D Top-Down Arcade Driving / Time-Management Game
- **1.2 Target Audience:** `[Describe age group & player profile]`
- **1.3 Game Concept & Visual Identity:** `[Explain the 3-district city rush concept and what makes it distinct beyond a basic tutorial]`
- **1.4 Game Objective:** `[Pick up passengers, follow the objective arrow & minimap, earn Speed Combo Tips, beat the fare quota before time runs out while keeping Car HP above 0]`

---

## 2. Game Design *(Shared)*
- **2.1 Core Gameplay Mechanics & Controls** *(Owner: Yasmine Ben Daoud)*
  - Movement, steering/drift, Nitro Boost, Car HP & collisions, controls summary table.
- **2.2 Game Rules, Scoring & Progression System** *(Owner: Fares Maalej)*
  - Passenger pickup/drop-off loop, countdown timer, Speed Combo Tips, Fare Quota, Win/Lose rules.
- **2.3 UI Design, Minimap & Save/Star System** *(Owner: Mohamed Ishak Sakkej)*
  - Screenshots + descriptions of Main Menu, Level Select (unlocks + 1–3 stars), In-Game HUD + Live Minimap, Pause Menu, Win & Game Over screens.
- **2.4 Audio-Visual Feedback** *(Owner: Fares Sellami)*
  - Visual style consistency, particles/flash/cash popups, BGM & SFX cues.

---

## 3. Level Design *(Shared — 1 Level per Designer)*
- **3.1 Level 1 — Morning Suburbs** *(Owner: Yasmine Ben Daoud)*
  - Screenshots/map (2–5 HUD screenshots), purpose, main challenge, layout justification.
- **3.2 Level 2 — Downtown Rush Hour** *(Owner: Fares Maalej)*
  - Screenshots/map (2–5 HUD screenshots), purpose, new challenges (roadblocks, tighter grid, pickups), difficulty jump from Level 1.
- **3.3 Level 3 — Night District** *(Owner: Ahmed Romdhane)*
  - Screenshots/map (2–5 HUD screenshots), purpose, new challenges (night visibility/headlights, Patrol Chase AI, VIP fares), difficulty jump from Level 2.
- **3.4 Overall Level Progression Summary Table** *(Owner: Ahmed Romdhane)*

---

## 4. Technical Implementation *(Shared — Each Member Documents Their Own Scripts)*
- **4.1 Engine & Project Architecture** *(Owner: Mohamed Ishak Sakkej)*
  - Unity `6000.6.12f1` (2D), folder structure (`Scenes`, `Scripts`, `Prefabs`, `Art`, `Audio`), decoupled `namespace TaxiRush2D` event architecture.
- **4.2 UI, Scene Flow, Save & Minimap Systems** *(Owner: Mohamed)* — `SceneFlowManager.cs`, `UIManager.cs`, `SaveManager.cs`, `MinimapController.cs`, `MainMenuController.cs`.
- **4.3 Player Driving & Health Systems** *(Owner: Yasmine)* — `TaxiController.cs`, `CarHealth.cs`.
- **4.4 Passenger Mission & Game Rules Systems** *(Owner: Fares Maalej)* — `GameManager.cs`, `PassengerManager.cs`, `ObjectiveArrow.cs`.
- **4.5 Traffic & Patrol AI Systems** *(Owner: Ahmed)* — `TrafficCarAI.cs`, `PatrolCarAI.cs`.
- **4.6 Audio & Pickup/Hazard Systems** *(Owner: Fares Sellami)* — `AudioManager.cs`, `PickupHazard.cs`.

---

## 5. Testing & Improvements *(Lead: Fares Sellami + All Members)*
- **5.1 Testing Method:** Who tested, devices/lab PCs used, full Menu-to-Level-3 walkthrough checklist.
- **5.2 Test & Bug-Fix Table:** Copy completed table from `Docs/TestingTable.md` with before/after evidence.

---

## 6. Asset Credits *(Owner: Fares Sellami)*
- Copy completed table from `Docs/AssetCredits.md` (all external sprites, tiles, UI, BGM, SFX, fonts with creator, source URL, and licence).

---

## 7. Team Contribution Record *(Compulsory — Compiled by Mohamed)*

| Member | Student ID | Assigned Responsibilities | Actual Contribution | Evidence / Reference |
| :--- | :--- | :--- | :--- | :--- |
| Mohamed Ishak Sakkej | SWE2409143 | Group Leader, UI/HUD, Scene Flow, Save/Stars, Minimap, Build & Report Compilation | | |
| Yasmine Ben Daoud | | Player Taxi Controller, Car Health, Level 1 (Suburbs) | | |
| Fares Maalej | | Passenger Mission Loop, Objective Arrow, Game Rules, Level 2 (Downtown) | | |
| Ahmed Romdhane | | Traffic AI, Patrol Chase AI, Level 3 (Night District) | | |
| Fares Sellami | | Consistent 2D Art, Pickups/Hazards, AudioManager, QA Lead & Asset Credits | | |

---

## Appendices
- **Appendix A:** Complete Development Log (from `Docs/DevelopmentLog.md`)
- **Appendix B:** Individual Contribution Records (all 5 members, 1–2 pages each)
- **Appendix C:** Assignment 2 Marking Rubrics (Appendices 1–4 + Final Mark Summary with all names & Student IDs filled in)
