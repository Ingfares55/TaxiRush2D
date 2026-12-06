# SWE 305 — Group Assignment 2: 2D Game Development
## Project Plan, Exact Task Division & AI Prompts — *Taxi Rush 2D*

- **Course:** SWE 305 — Game Design and Development (Xiamen University Malaysia)
- **Engine:** **Unity `6000.6.12f1`** (2D) — every member must use this exact version
- **Final Submission Deadline:** **18 December 2026, 11:59 PM (Moodle)**
- **Group Leader:** Mohamed Ishak Sakkej (`SWE2409143`)
- **Group Members (5):** Mohamed Ishak Sakkej, Yasmine Ben Daoud, Fares Maalej, Ahmed Romdhane, Fares Sellami

---

## 1. Game Concept Summary — *Taxi Rush 2D*

A fast-paced **2D Top-Down Taxi Driving Game** in Unity. You drive a taxi across 3 distinct city districts, pick up passengers, follow a directional arrow + live 2D minimap to drop-off zones, dodge moving traffic and hazards, manage **Car HP** and **Nitro Boost**, earn **Speed Combo Tips**, and beat the **Fare Quota** before time runs out to unlock the next district and earn **1–3 Stars**.

- **Level 1 (`Level1_Suburbs.unity`):** Wide roads, light traffic, teaches driving, pickup/drop-off arrow, and timer/fare loop.
- **Level 2 (`Level2_Downtown.unity`):** Tighter city grid, heavier traffic, roadblocks/hazards, Speed Combo Tips, and repair/nitro pickups.
- **Level 3 (`Level3_Night.unity`):** Night atmosphere with headlights, tighter timer, VIP high-value fares, and a **Patrol Car** that chases you if you crash or trigger speed zones.

> **Grading Reminder:** 30% is shared (22% Prototype + 8% Report) and **10% is individual** (5% verifiable Unity/Git contribution + 5% Week 12 live demo & Q&A). Every member must commit their own Unity work on their own branch and be able to explain it in Q&A.

---

## 2. Exact File, Scene & Branch Ownership (Zero-Conflict Map)

| Member | Git Branch | Owned Scene | Owned Scripts & Folders (Edit ONLY These) |
| :--- | :--- | :--- | :--- |
| **Mohamed Ishak Sakkej** (`SWE2409143`) | `feature/mohamed-ui-flow` | `Assets/Scenes/MainMenu.unity` | `Assets/Scripts/UI/` (`SceneFlowManager.cs`, `UIManager.cs`, `SaveManager.cs`, `MinimapController.cs`), UI Prefabs (`HUDCanvas`, `MinimapCamera`), Final `.exe` Build |
| **Yasmine Ben Daoud** | `feature/yasmine-player-l1` | `Assets/Scenes/Level1_Suburbs.unity` | `Assets/Scripts/Player/` (`TaxiController.cs`, `CarHealth.cs`), Player Taxi Prefab |
| **Fares Maalej** | `feature/maalej-missions-l2` | `Assets/Scenes/Level2_Downtown.unity` | `Assets/Scripts/Core/` (`GameManager.cs`, `PassengerManager.cs`, `ObjectiveArrow.cs`), Passenger/Zone Prefabs |
| **Ahmed Romdhane** | `feature/ahmed-traffic-l3` | `Assets/Scenes/Level3_Night.unity` | `Assets/Scripts/Traffic/` (`TrafficCarAI.cs`, `PatrolCarAI.cs`), Traffic & Patrol Prefabs |
| **Fares Sellami** | `feature/sellami-audio-visuals` | Shared Art/Audio/QA | `Assets/Scripts/AudioVisual/` (`AudioManager.cs`, `PickupHazard.cs`), `Assets/Art/`, `Assets/Audio/`, Pickup/Hazard/VFX Prefabs |

---

## 3. Shared Integration Contracts (DO NOT BREAK)

All scripts live inside **`namespace TaxiRush2D`** and use **Unity 6 APIs** (`rb.linearVelocity`, `FindFirstObjectByType`, `TMPro`). Do **not** rename these public classes, tags, or events:

- **Player Tag:** Player taxi GameObject must have Tag = `"Player"` and `Rigidbody2D` (`gravityScale = 0`).
- **`GameManager.Instance` (Fares Maalej):**
  - Events: `OnTimerUpdated(float)`, `OnFareUpdated(int, int)`, `OnComboUpdated(int)`, `OnLevelWon()`, `OnLevelLost(string)`
  - Methods: `AddFare(int baseAmount, bool fastDeliveryBonus)`, `TriggerWin()`, `TriggerLose(string reason)`
- **`CarHealth` (Yasmine):**
  - Events: `OnHealthChanged(float normalized)`, `OnCarDestroyed()`
  - Methods: `TakeDamage(float amount)`, `Heal(float amount)`
- **`TaxiController` (Yasmine):**
  - Event: `OnNitroChanged(float normalized)`
  - Method: `AddNitro(float amount)`
- **`AudioManager.Instance` (Fares Sellami):**
  - Methods: `PlayBGM(AudioClip, float)`, `PlaySFX(AudioClip, float)` + convenience SFX helpers (`PlayCrash`, `PlayPickup`, `PlayCash`, `PlayNitro`, `PlayHorn`, `PlaySiren`, `PlayButtonClick`)
- **`SaveManager.Instance` & `SceneFlowManager.Instance` & `UIManager.Instance` (Mohamed):**
  - `SaveManager`: `GetHighestUnlockedLevel()`, `IsLevelUnlocked(int)`, `GetBestFare(int)`, `GetBestStars(int)`, `RecordLevelWin(int levelNumber, int fareEarned, int targetQuota)`
  - `SceneFlowManager`: `LoadMainMenu()`, `LoadLevel(int)`, `RestartCurrentLevel()`, `LoadNextLevel()`, `TogglePause()`, `SetPaused(bool)`, `QuitGame()`

---

## 4. Exact Responsibilities by Member (What, Where & When)

### 1. Mohamed Ishak Sakkej (`SWE2409143`) — Group Leader | UI, Scene Flow, Save System, Minimap & Build Lead
- **Where:** Branch `feature/mohamed-ui-flow` | Scene `MainMenu.unity` | `Assets/Scripts/UI/`
- **Unity Tasks:**
  - Maintain starter repo, GitHub merges, and organized folders (`Scenes`, `Scripts`, `Prefabs`, `Art`, `Audio`).
  - Build **Main Menu, Level Select** (locked/unlocked states + saved Best Fare & 1–3 Stars), **Pause Menu** (`Esc`/button), **Win**, and **Game Over** screens (`SceneFlowManager.cs`).
  - Build reusable **In-Game HUD Prefab** (`UIManager.cs`: Timer, Fare/Quota, Combo, Car HP bar, Nitro bar, Level Title).
  - Build **Persistent Save & 3-Star Unlock System** (`SaveManager.cs` using `PlayerPrefs`) so progress persists across sessions.
  - Build **Live 2D Minimap Prefab** (`MinimapController.cs` + Orthographic Camera → `RenderTexture` → HUD `RawImage`).
  - Export final playable **Windows `.exe` build** (or WebGL) and capture **2–5 HUD screenshots per level**.
- **Report & Submission Tasks:** Write **Section 1 (Game Overview)**, **UI/Save/Minimap (Sections 2 & 4)**, **Section 7 (Team Contribution Record)**, compile the final **15–25 page PDF**, slides, Drive link, and `GroupName_Assignment2.zip`.
- **Deadlines:** Repo live **Dec 8** → UI/Save/Minimap prefabs ready **Dec 12** → Build & screenshots **Dec 16** → Final Moodle upload **Dec 18 (before 11:59 PM)**.

### 2. Yasmine Ben Daoud — Player Taxi Mechanics & Level 1 Designer
- **Where:** Branch `feature/yasmine-player-l1` | Scene `Level1_Suburbs.unity` | `Assets/Scripts/Player/`
- **Unity Tasks:**
  - Implement **Player Taxi Controller** (`TaxiController.cs`): responsive top-down WASD/Arrow driving, steering/drift damping, and **Nitro Boost** (`Shift`/`Space` with drain & cooldown) firing `OnNitroChanged`.
  - Implement **Car Health & Collision System** (`CarHealth.cs`): crash speed threshold damage, repair healing, `OnHealthChanged`, and calling `GameManager.Instance.TriggerLose(...)` at 0 HP.
  - Create the reusable **Player Taxi Prefab** (Tag `"Player"`, `Rigidbody2D`, `Collider2D`, `TaxiController`, `CarHealth`).
  - Design & build **Level 1 — Morning Suburbs** (`Level1_Suburbs.unity`): Tilemap roads, colliders, spawn points, light traffic placement, and onboarding flow.
- **Report & Testing Tasks:** Write **Controls & Driving Mechanics (Section 2)**, **Level 1 Design (Section 3)**, your scripts in **Section 4**, and log bugs/fixes in `Docs/TestingTable.md`.
- **Deadlines:** Driving/HP scripts + Taxi prefab **Dec 12** → `Level1_Suburbs.unity` complete **Dec 14** → Report & Dev Log **Dec 17**.

### 3. Fares Maalej — Passenger Mission Loop, Scoring & Level 2 Designer
- **Where:** Branch `feature/maalej-missions-l2` | Scene `Level2_Downtown.unity` | `Assets/Scripts/Core/`
- **Unity Tasks:**
  - Implement **Passenger Pickup & Drop-Off System** (`PassengerManager.cs`): spawn passengers at pickup points, trigger pickup/drop-off zones when `"Player"` stops/enters, and spawn next passenger.
  - Implement **Objective Arrow** (`ObjectiveArrow.cs`): smoothly rotates to point toward active pickup/drop-off target (different color/icon for pickup vs drop-off).
  - Implement **Game Rules & Progression** (`GameManager.cs`): countdown timer, fare payouts, **Speed Combo Tip multiplier** (bonus for fast deliveries), Win/Lose triggers, and calling `SaveManager.Instance.RecordLevelWin(...)` on win.
  - Design & build **Level 2 — Downtown Rush Hour** (`Level2_Downtown.unity`): tighter city grid, roadblock/construction layouts, and repair/nitro pickup placements.
- **Report & Testing Tasks:** Write **Game Rules & Progression (Section 2)**, **Level 2 Design (Section 3)**, your scripts in **Section 4**, and log bugs/fixes in `Docs/TestingTable.md`.
- **Deadlines:** Mission/Score scripts + prefabs **Dec 12** → `Level2_Downtown.unity` complete **Dec 14** → Report & Dev Log **Dec 17**.

### 4. Ahmed Romdhane — Traffic AI, Patrol Chase & Level 3 Designer
- **Where:** Branch `feature/ahmed-traffic-l3` | Scene `Level3_Night.unity` | `Assets/Scripts/Traffic/`
- **Unity Tasks:**
  - Implement **Civilian Traffic AI** (`TrafficCarAI.cs`): waypoint-following cars & trucks that steer smoothly along road lanes and slow/stop cleanly for obstacles ahead.
  - Implement **Level 3 Patrol Chase AI** (`PatrolCarAI.cs`): patrols waypoints until player enters detection radius or crashes nearby, then chases player and applies contact damage.
  - Create reusable **Traffic Car, Truck & Patrol Car Prefabs** so Levels 1–3 can drop them in easily.
  - Design & build **Level 3 — Night District** (`Level3_Night.unity`): dark/night atmosphere (overlay + headlights), tight intersections, patrol routes, and high-value VIP drop-offs.
- **Report & Testing Tasks:** Write **Level 3 Design & Overall Difficulty Progression (Section 3)**, your scripts in **Section 4**, and log bugs/fixes in `Docs/TestingTable.md`.
- **Deadlines:** Traffic/Patrol AI scripts + prefabs **Dec 12** → `Level3_Night.unity` complete **Dec 14** → Report & Dev Log **Dec 17**.

### 5. Fares Sellami — Visual Style, Pickups/Hazards, Audio System & QA Lead
- **Where:** Branch `feature/sellami-audio-visuals` | `Assets/Scripts/AudioVisual/`, `Assets/Art/`, `Assets/Audio/`
- **Unity Tasks:**
  - Source and commit a **consistent CC0 2D top-down asset pack** (e.g., Kenney Racing + City + UI packs) by **Dec 8** so all 3 levels, cars, roads, and UI share one clean visual style.
  - Implement **Pickups, Hazards & Visual Feedback** (`PickupHazard.cs`): Repair Wrench, Nitro Refill, Roadblock/Cone hazards, plus tire-skid trails, nitro flame particles, crash flash, and floating `+$` cash popup.
  - Implement **Audio System** (`AudioManager.cs`): BGM (menu, daytime, intense night/low-time) + balanced SFX (`PlayCrash`, `PlayPickup`, `PlayCash`, `PlayNitro`, `PlayHorn`, `PlaySiren`, `PlayButtonClick`).
  - Lead **Full Playthrough QA** (Menu → Level 1 → Level 2 → Level 3 → End screens) and finalize `Docs/TestingTable.md`.
- **Report & Testing Tasks:** Write **Section 6 (`Docs/AssetCredits.md` — creator, URL, licence)**, **Visual/Audio Feedback (Sections 2 & 4)**, and compile **Section 5 (Testing & Improvements)**.
- **Deadlines:** Shared CC0 art pack **Dec 8** → Audio & Pickup/Hazard prefabs **Dec 12** → Full QA table **Dec 16** → Report & Dev Log **Dec 17**.

---

## 5. Mandatory Individual Tasks (ALL 5 Members — 10% Grade)

1. **Development Log (`Docs/DevelopmentLog.md`):** Log every completed task with Date + Proof (Git commit, file name, or screenshot).
2. **Individual Contribution Record (1–2 pages):** Your role, completed tasks, Unity files/prefabs you made, proof, and a **150–250 word reflection**.
3. **Week 12 Live Demo & Q&A:** Attend and explain your own part (**1.5–2 mins**), including at least one design/technical decision and why.

---

## 6. Copy-Paste AI Prompts (One Per Member — Zero Conflicts)

> **How to use:** Drop this file (`TaxiRush2D_Group_Task_Division.md`) into your AI coding assistant (Antigravity, Claude, Cursor, etc.) inside the cloned `TaxiRush2D` repo, then paste **your own prompt below**.

### Prompt for Mohamed Ishak Sakkej (UI, Scene Flow, Save System & Minimap)
```text
I am Mohamed Ishak Sakkej (Group Leader) working on the Unity 6000.6.12f1 2D project TaxiRush2D.
Read TaxiRush2D_Group_Task_Division.md first and follow Section 2 and Section 3 strictly.

My Git branch: feature/mohamed-ui-flow
Files I OWN and MAY edit:
- Assets/Scenes/MainMenu.unity
- Assets/Scripts/UI/SceneFlowManager.cs
- Assets/Scripts/UI/UIManager.cs
- Assets/Scripts/UI/SaveManager.cs
- Assets/Scripts/UI/MinimapController.cs
- UI & Minimap prefabs in Assets/Prefabs/ (HUDCanvas, MinimapCamera)

DO NOT modify any teammate's scenes (Level1_Suburbs, Level2_Downtown, Level3_Night) or scripts outside Assets/Scripts/UI/.
Keep all code inside namespace TaxiRush2D and use Unity 6 APIs (TMPro, FindFirstObjectByType, both Input System & Legacy Input compatibility).

Tasks to complete:
1. Build a clean, responsive Main Menu + Level Select UI in MainMenu.unity that reads SaveManager.Instance to lock/unlock Levels 1-3 and display Best Fare and 1-3 Stars per level.
2. Build a reusable HUDCanvas prefab wired to UIManager.cs (Timer, Fare/Quota, Combo popup, Car HP slider, Nitro slider, Minimap RawImage, Pause panel, Win panel with Stars + Next Level, Game Over panel with Retry + Main Menu).
3. Build a reusable MinimapCamera prefab with MinimapController.cs outputting to a RenderTexture.
4. Connect UIManager and SaveManager cleanly to GameManager.Instance, CarHealth, and TaxiController events without breaking any contract in Section 3.
5. Verify zero C# compile errors.
```

### Prompt for Yasmine Ben Daoud (Player Taxi Mechanics & Level 1)
```text
I am Yasmine Ben Daoud working on the Unity 6000.6.12f1 2D project TaxiRush2D.
Read TaxiRush2D_Group_Task_Division.md first and follow Section 2 and Section 3 strictly.

My Git branch: feature/yasmine-player-l1
Files I OWN and MAY edit:
- Assets/Scenes/Level1_Suburbs.unity
- Assets/Scripts/Player/TaxiController.cs
- Assets/Scripts/Player/CarHealth.cs
- Player Taxi prefab in Assets/Prefabs/PlayerTaxi.prefab

DO NOT modify MainMenu.unity, Level2_Downtown.unity, Level3_Night.unity, or scripts outside Assets/Scripts/Player/.
Keep all code inside namespace TaxiRush2D, use Unity 6 APIs (rb.linearVelocity, NOT rb.velocity), and preserve all public method/event signatures in Section 3 (TaxiController.OnNitroChanged, TaxiController.AddNitro, CarHealth.OnHealthChanged, CarHealth.OnCarDestroyed, CarHealth.TakeDamage, CarHealth.Heal).

Tasks to complete:
1. Implement responsive 2D top-down driving in TaxiController.cs (WASD/Arrows acceleration, reverse, steering that scales with speed, lateral drift damping, and Shift/Space Nitro Boost with drain/recharge firing OnNitroChanged).
2. Implement crash damage in CarHealth.cs using collision.relativeVelocity.magnitude >= minCrashSpeed, Heal(), and GameManager.Instance.TriggerLose("Your taxi broke down!") at 0 HP. Call AudioManager.Instance if present.
3. Build PlayerTaxi.prefab with Tag "Player", Rigidbody2D (gravityScale = 0), BoxCollider2D, TaxiController, and CarHealth.
4. Build Level1_Suburbs.unity (Morning Suburbs): clean Tilemap road layout with wide streets, building colliders, player spawn, and light traffic/passenger spawn markers.
5. Verify zero C# compile errors.
```

### Prompt for Fares Maalej (Passenger Mission Loop, Scoring & Level 2)
```text
I am Fares Maalej working on the Unity 6000.6.12f1 2D project TaxiRush2D.
Read TaxiRush2D_Group_Task_Division.md first and follow Section 2 and Section 3 strictly.

My Git branch: feature/maalej-missions-l2
Files I OWN and MAY edit:
- Assets/Scenes/Level2_Downtown.unity
- Assets/Scripts/Core/GameManager.cs
- Assets/Scripts/Core/PassengerManager.cs
- Assets/Scripts/Core/ObjectiveArrow.cs
- Mission prefabs in Assets/Prefabs/ (PassengerPickupZone, DropOffZone, ObjectiveArrow)

DO NOT modify MainMenu.unity, Level1_Suburbs.unity, Level3_Night.unity, or scripts outside Assets/Scripts/Core/.
Keep all code inside namespace TaxiRush2D and preserve all public method/event signatures in Section 3 (GameManager.OnTimerUpdated, OnFareUpdated, OnComboUpdated, OnLevelWon, OnLevelLost, AddFare, TriggerWin, TriggerLose).

Tasks to complete:
1. Complete GameManager.cs: level number field (1-3), countdown timer, fare quota, Speed Combo Tip multiplier (with time window for fast deliveries + small bonus time on delivery), and call SaveManager.Instance?.RecordLevelWin(...) on win.
2. Complete PassengerManager.cs: spawn a passenger at a random pickup point, detect Tag "Player" entering pickup zone (slow/stop or trigger), then activate a distinct drop-off zone and award fare + combo on arrival.
3. Complete ObjectiveArrow.cs: smoothly point toward PassengerManager.ActiveTarget and change tint/icon between Pickup mode and Drop-Off mode.
4. Build Level2_Downtown.unity (Downtown Rush Hour): tighter downtown Tilemap grid, multiple pickup/drop-off points, roadblock hazard placements, and repair/nitro pickup spots.
5. Verify zero C# compile errors.
```

### Prompt for Ahmed Romdhane (Traffic AI, Patrol Chase & Level 3)
```text
I am Ahmed Romdhane working on the Unity 6000.6.12f1 2D project TaxiRush2D.
Read TaxiRush2D_Group_Task_Division.md first and follow Section 2 and Section 3 strictly.

My Git branch: feature/ahmed-traffic-l3
Files I OWN and MAY edit:
- Assets/Scenes/Level3_Night.unity
- Assets/Scripts/Traffic/TrafficCarAI.cs
- Assets/Scripts/Traffic/PatrolCarAI.cs
- Traffic & Patrol prefabs in Assets/Prefabs/ (TrafficCar, TrafficTruck, PatrolCar)

DO NOT modify MainMenu.unity, Level1_Suburbs.unity, Level2_Downtown.unity, or scripts outside Assets/Scripts/Traffic/.
Keep all code inside namespace TaxiRush2D and use Unity 6 APIs (rb.linearVelocity if using Rigidbody2D, FindFirstObjectByType). Interact with the player only via Tag "Player" and CarHealth.TakeDamage(float).

Tasks to complete:
1. Complete TrafficCarAI.cs: smooth waypoint-following movement and rotation for civilian cars and trucks, plus a short front Physics2D.Raycast check so traffic slows/stops cleanly instead of piling up.
2. Complete PatrolCarAI.cs: patrol waypoints until the Player enters detectionRadius or AlertPatrol() is triggered; switch to chase mode with higher speed, siren SFX via AudioManager.Instance if present, and apply contactDamage to CarHealth on collision (with brief damage cooldown).
3. Create reusable TrafficCar, TrafficTruck, and PatrolCar prefabs in Assets/Prefabs/.
4. Build Level3_Night.unity (Night District): darker night city Tilemap, tight intersections, patrol routes, VIP drop-off locations, and night lighting/headlight feel.
5. Verify zero C# compile errors.
```

### Prompt for Fares Sellami (Visual Style, Pickups/Hazards, Audio & QA Lead)
```text
I am Fares Sellami working on the Unity 6000.6.12f1 2D project TaxiRush2D.
Read TaxiRush2D_Group_Task_Division.md first and follow Section 2 and Section 3 strictly.

My Git branch: feature/sellami-audio-visuals
Files I OWN and MAY edit:
- Assets/Scripts/AudioVisual/AudioManager.cs
- Assets/Scripts/AudioVisual/PickupHazard.cs
- Assets/Art/ (Sprites, Tilemaps, UI)
- Assets/Audio/ (BGM, SFX)
- Pickup/Hazard/VFX prefabs in Assets/Prefabs/
- Docs/AssetCredits.md and Docs/TestingTable.md

DO NOT modify MainMenu.unity, Level1_Suburbs.unity, Level2_Downtown.unity, Level3_Night.unity, or scripts outside Assets/Scripts/AudioVisual/.
Keep all code inside namespace TaxiRush2D and preserve AudioManager.Instance and PickupHazard public contracts in Section 3.

Tasks to complete:
1. Organize a consistent 2D top-down CC0 art pack (cars, roads, buildings, pickups, UI) inside Assets/Art/ and record every external source (creator, URL, licence) in Docs/AssetCredits.md.
2. Complete AudioManager.cs: persistent BGM playback (menu, daytime, night/rush) and clean convenience SFX methods (PlayCrash, PlayPickup, PlayCash, PlayNitro, PlayHorn, PlaySiren, PlayButtonClick) with balanced volumes.
3. Complete PickupHazard.cs and create reusable prefabs for RepairWrench (heals CarHealth), NitroRefill (calls TaxiController.AddNitro), and RoadblockHazard (damages CarHealth), plus visual feedback (particles/flash/floating +$ popup).
4. Keep Docs/TestingTable.md updated as QA Lead across full Menu-to-Level-3 playthroughs.
5. Verify zero C# compile errors.
```

---

## 7. Quick Action Items for Today (Reply in Group Chat)

1. Confirm you have read your role and AI prompt.
2. Send your **Student ID** (for the report cover page & contribution table).
3. Send your **GitHub username** (so Mohamed can add you to the repo).
4. Suggest a **Group Name** if we haven't picked one yet!
