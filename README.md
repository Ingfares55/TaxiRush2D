# Taxi Rush 2D â€” SWE 305 Group Assignment 2

A 2D Top-Down Taxi Driving prototype built in **Unity 6 (`6000.6.12f1`)** for **SWE 305: Game Design and Development** (Xiamen University Malaysia).

- **Submission Deadline:** 18 December 2026, 11:59 PM (Moodle)
- **Group Leader:** Mohamed Ishak Sakkej (`SWE2409143`)

---

## 1. Quick Start (For All Team Members)

1. **Install Unity `6000.6.12f1`** via Unity Hub (everyone must use the exact same version).
2. **Clone the repository:**
   ```bash
   git clone https://github.com/isaac2606/TaxiRush2D.git
   cd TaxiRush2D
   ```
3. **Create your own branch** before making any changes:
   ```bash
   git checkout -b feature/<your-branch-name>
   ```
4. **Open `TaxiRush2D` in Unity Hub** â†’ wait for Unity to import packages and generate `.meta` files.
5. **Work inside your assigned scripts and scene** (see table below) to avoid merge conflicts.
6. **Commit & push regularly** â€” your Git history is direct evidence for the 5% Individual Contribution mark!
   ```bash
   git add -A
   git commit -m "Implement <feature name>"
   git push -u origin feature/<your-branch-name>
   ```

---

## 2. Folder Structure & File Ownership

| Member | Branch Name | Assigned Unity Scene | Assigned Scripts / Assets |
| :--- | :--- | :--- | :--- |
| **Mohamed Ishak Sakkej** (`SWE2409143`) | `feature/mohamed-ui-flow` | `MainMenu.unity` | `Assets/Scripts/UI/` (`SceneFlowManager.cs`, `UIManager.cs`, `SaveManager.cs`, `MinimapController.cs`), HUD/Minimap/Pause/End UI, Final Build |
| **Yasmine Ben Daoud** | `feature/yasmine-player-l1` | `Level1_Suburbs.unity` | `Assets/Scripts/Player/` (`TaxiController.cs`, `CarHealth.cs`) |
| **Fares Maalej** | `feature/maalej-missions-l2` | `Level2_Downtown.unity` | `Assets/Scripts/Core/` (`GameManager.cs`, `PassengerManager.cs`, `ObjectiveArrow.cs`) |
| **Ahmed Romdhane** | `feature/ahmed-traffic-l3` | `Level3_Night.unity` | `Assets/Scripts/Traffic/` (`TrafficCarAI.cs`, `PatrolCarAI.cs`) |
| **Fares Sellami** | `feature/sellami-audio-visuals` | Shared Art/Audio/QA | `Assets/Scripts/AudioVisual/` (`AudioManager.cs`, `PickupHazard.cs`), `Assets/Art/`, `Assets/Audio/` |

---

## 3. Shared Documentation Templates (`Docs/`)

- [`Docs/Task_Division.md`](Docs/Task_Division.md) â€” Full task split, mini-deadlines, and shared contracts.
- [`Docs/DevelopmentLog.md`](Docs/DevelopmentLog.md) â€” **Update this after every task** (required for Report Appendix A).
- [`Docs/Individual_Contribution_Record_Template.md`](Docs/Individual_Contribution_Record_Template.md) â€” Individual 1â€“2 page contribution record template (required for Report Appendix B).
- [`Docs/Group_Report_Template.md`](Docs/Group_Report_Template.md) â€” Full 7-section Group Report outline showing who writes each part.
- [`Docs/TestingTable.md`](Docs/TestingTable.md) â€” Log bugs found and fixes made (required for Report Section 5).
- [`Docs/AssetCredits.md`](Docs/AssetCredits.md) â€” Record every external art/audio asset with creator, URL, and licence (required for Report Section 6).

---

## 4. Golden Rules to Avoid Broken Merges

- **Never** commit `Library/`, `Temp/`, `Obj/`, or `Build/` (`.gitignore` already blocks them).
- **Never** edit another teammate's `.unity` scene without messaging the group chat first.
- **Always** `git pull origin main` before starting a new work session.
- **Always** commit `.meta` files together with any new script, sprite, audio clip, or prefab.
