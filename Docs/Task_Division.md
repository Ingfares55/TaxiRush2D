# SWE 305 — Group Assignment 2: 2D Game Development
## Project Plan & Task Division — *Taxi Rush 2D*

- **Course:** SWE 305 — Game Design and Development
- **Engine:** Unity 2D (Everyone must use the exact same Unity version)
- **Final Submission Deadline:** **18 December 2026, 11:59 PM (Moodle)**
- **Group Leader:** Mohamed Ishak Sakkej (`SWE2409143`)
- **Group Members (5):** Mohamed Ishak Sakkej, Yasmine Ben Daoud, Fares Maalej, Ahmed Romdhane, Fares Sellami

---

## 1. Game Concept Summary — *Taxi Rush 2D*

A fast-paced **2D Top-Down Taxi Driving Game** in Unity. You drive a taxi across 3 distinct city districts, pick up passengers, follow the directional arrow to drop-off zones, dodge moving traffic and hazards, manage your **Car HP** and **Nitro Boost**, and hit the **Fare Quota** before time runs out.

- **Level 1 — Morning Suburbs:** Wide roads, light traffic, teaches driving, pickup/drop-off arrow, and timer/fare loop.
- **Level 2 — Downtown Rush Hour:** Tighter city grid, heavier traffic, roadblocks/hazards, Speed Combo Tips, and repair/nitro pickups.
- **Level 3 — Night District:** Night atmosphere with headlights, tighter timer, VIP high-value fares, and a **Patrol Car** that chases you if you crash or trigger speed zones.

> **Important Grading Reminder:** 30% of the mark is shared (22% Game + 8% Report), and **10% is marked individually** (5% verifiable Unity contribution + 5% Week 12 live demo & Q&A). Every member must contribute directly to the Unity project and be able to explain their own work.

---

## 2. Exact Responsibilities by Member

### 1. Mohamed Ishak Sakkej (`SWE2409143`) — Group Leader | Game UI, Scene Flow & Build Lead
- **Unity Tasks:**
  - Set up the starter Unity project & GitHub repository (`Scenes`, `Scripts`, `Prefabs`, `Art`, `Audio`, `.gitignore`, Build Settings).
  - Build **Main Menu, Level Select, Pause Menu** (freezes gameplay & timer cleanly), **Level Complete / Win**, and **Game Over** screens (`SceneFlowManager.cs`).
  - Build the **In-Game HUD** (`UIManager.cs`): Timer, Cash/Fare counter, Car HP bar, Nitro bar, and Level Goal display.
  - Ensure smooth navigation & restart across all screens without closing the game.
  - Export the final playable **Windows `.exe` build** (or WebGL) and capture **2–5 HUD screenshots per level**.
- **Report & Submission Tasks:**
  - Write **Section 1 (Game Overview)**, the **UI Design subsection (Section 2)**, and maintain **Section 7 (Team Contribution Record)** + the shared **Development Log**.
  - Compile the final **15–25 page PDF report**, **presentation slides**, shared Drive link, and **`GroupName_Assignment2.zip`**.

---

### 2. Yasmine Ben Daoud — Player Taxi Mechanics & Level 1 Designer
- **Unity Tasks:**
  - Build the **Player Taxi Controller** (`TaxiController.cs`): responsive 2D top-down driving, steering/drift feel, and **Nitro Boost** (speed burst + cooldown).
  - Build the **Car Health & Collision System** (`CarHealth.cs`): taking damage from crashes/hazards, repair healing, and triggering Game Over at 0 HP.
  - Design and build **Level 1 — Morning Suburbs** (`Level1_Suburbs.unity`): Tilemap road layout, colliders, player spawn, light traffic paths, and smooth onboarding difficulty.
- **Report & Testing Tasks:**
  - Write **Controls & Core Driving Mechanics (Section 2)**, **Level 1 Design (Section 3)**, and your scripts in **Section 4 (Technical Implementation)**.
  - Playtest driving physics & Level 1 and log bugs/fixes in **Section 5 (Testing Table)**.

---

### 3. Fares Maalej — Passenger Mission Loop, Scoring & Level 2 Designer
- **Unity Tasks:**
  - Build the **Passenger Pickup & Drop-Off System** (`PassengerManager.cs`, `ObjectiveArrow.cs`): spawning passengers, pickup/drop-off trigger zones, and a rotating directional arrow pointing toward the active pickup/destination.
  - Build **Game Rules & Progression** (`GameManager.cs`): fare payouts, **Speed Combo Tip multiplier**, countdown timer, level quota Win/Lose triggers, and level-to-level unlocks.
  - Design and build **Level 2 — Downtown Rush Hour** (`Level2_Downtown.unity`): tighter intersections, roadblock/construction layouts, and repair/nitro pickup placements.
- **Report & Testing Tasks:**
  - Write **Game Rules & Progression (Section 2)**, **Level 2 Design (Section 3)**, and your scripts in **Section 4 (Technical Implementation)**.
  - Playtest mission flow/scoring & Level 2 and log bugs/fixes in **Section 5 (Testing Table)**.

---

### 4. Ahmed Romdhane — Traffic AI, Patrol Chase & Level 3 Designer
- **Unity Tasks:**
  - Build **Civilian Traffic AI** (`TrafficCarAI.cs`): waypoint-following cars & trucks that move smoothly along road lanes and collide/react cleanly across all 3 levels.
  - Build **Level 3 Patrol Chase AI** (`PatrolCarAI.cs`): patrol/police car that activates and chases the taxi if the player crashes or triggers speed zones in Level 3.
  - Design and build **Level 3 — Night District** (`Level3_Night.unity`): dark/night atmosphere (overlay + headlights), tight intersections, patrol routes, and high-value VIP drop-offs.
- **Report & Testing Tasks:**
  - Write **Level 3 Design & Overall Difficulty Progression (Section 3)** and your scripts in **Section 4 (Technical Implementation)**.
  - Playtest traffic/chase AI & Level 3 and log bugs/fixes in **Section 5 (Testing Table)**.

---

### 5. Fares Sellami — Visual Style, Pickups/Hazards, Audio System & QA Lead
- **Unity Tasks:**
  - Source and set up a **consistent 2D top-down asset pack** (e.g., Kenney Racing + City + UI CC0 packs) by **Dec 8** so all 3 levels, cars, roads, and UI share one clean visual style.
  - Build **Pickups, Hazards & Visual Feedback** (`PickupHazard.cs`): roadblock/cone hazards, repair wrench & nitro refills, tire-skid trails, nitro flames, crash flash, and floating `+$` cash feedback.
  - Build the **Audio System** (`AudioManager.cs`): BGM (menu, daytime, intense night/low-time) + balanced SFX (engine hum, horn, tire drift, crash, pickup chime, cash register, nitro, patrol siren, UI clicks).
- **Report & Testing Tasks:**
  - Write **Section 6 (Complete Asset Credits — creator, link & licence)** and **Visual/Audio Feedback (Sections 2 & 4)**.
  - Lead **Section 5 (Testing & Improvements)**: run full Menu-to-Level-3 QA playthroughs and compile the team's final test & bug-fix table.

---

## 3. Mandatory Individual Tasks (ALL 5 Members)

To get full marks on the **10% individual grade**:
1. **Development Log:** Record every task you complete with **Date | Task | Status | Proof** (Git commit, file name, or screenshot).
2. **Individual Contribution Record (1–2 pages):** List your role, tasks completed, Unity files/objects you created, evidence, and a **150–250 word reflection** on challenges faced & what you learned.
3. **Week 12 Live Demo & Q&A:** Attend in person and explain your own part (**1.5–2 minutes**), including at least one design/technical decision you made and why.

---

## 4. Team Schedule & Mini-Deadlines (Dec 6 – Dec 18)

| Target Date | Milestone | Who |
| :--- | :--- | :--- |
| **Dec 8 (Tue)** | Starter Unity repo live on GitHub + consistent CC0 art/tile pack added | Mohamed + Fares Sellami |
| **Dec 12 (Sat)** | Core Unity scripts complete (Driving, Passengers/Score, Traffic/Patrol AI, Pickups/Audio, Menus/HUD) | Everyone |
| **Dec 14 (Mon)** | All 3 levels built, connected, and merged into one playable prototype (**Feature Freeze**) | Everyone |
| **Dec 16 (Wed)** | Full QA playtest, bug fixes, Windows `.exe` export, and 2–5 HUD screenshots per level | Fares Sellami + Mohamed + Everyone |
| **Dec 17 (Thu)** | All report sections, Dev Log entries, and Individual Contribution Records sent to Mohamed | Everyone |
| **Dec 18 (Fri, before 11:59 PM)** | Final PDF report, slides, Drive link, and `GroupName_Assignment2.zip` submitted on Moodle | Mohamed |

---

## 5. Git & Unity Rules (To Avoid Merge Conflicts)

1. Use the **exact same Unity version** set in the starter repo.
2. Work on **your own branch** (e.g., `feature/yasmine-player-l1`, `feature/maalej-missions-l2`, `feature/ahmed-traffic-l3`, `feature/sellami-audio-visuals`, `feature/mohamed-ui-flow`) and commit regularly — your Git history is direct proof of your individual contribution.
3. Keep each level in its **own `.unity` scene file** (`Level1_Suburbs`, `Level2_Downtown`, `Level3_Night`) so nobody overwrites each other's scene work.
4. Never delete `.gitignore` or commit the `Library/` folder.

---

## 6. Quick Action Items for Today (Reply in Group Chat)

1. Confirm you have read and agreed to your role.
2. Send your **Student ID** (for the report cover page & contribution table).
3. Send your **GitHub username** (so Mohamed can add you to the repo).
4. Suggest a **Group Name** if we haven't picked one yet!
