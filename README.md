# Introduction to Game Development with Unity

**Instructor:** William Almond
**Institution:** Olympic College
**Format:** 5-hour hands-on workshop

---

## What We Build

A 3D coin-collecting game in Unity from scratch. By the end of class, students will have a playable game with:

- A player that moves and jumps with keyboard/controller input
- Spinning collectible coins that disappear on contact
- A live score display
- A "You Win" screen when all coins are collected
- A toggleable pause menu

---

## Repository Contents

| File / Folder | Description |
|---|---|
| `scripts.html` | **Start here.** Open in any browser. Step-by-step build guide with copy-paste scripts, Unity 5 vs 6 differences, and a common errors table. No internet required. |
| `Game Dev with Unity 3D.pdf` | Slide deck for the class presentation |
| `Game Dev with Unity 3D.pptx` | Editable source for the slides |
| `Collect Coins/` | Instructor's reference Unity project (Unity 6) |

---

## For Students

**You do not need to download this repository.** Your instructor will provide `scripts.html` on a USB drive or share the link.

Open `scripts.html` in any web browser and follow along step by step. It works offline.

---

## Unity Version Notes

This class is designed to work on **Unity 5 through Unity 6**. The `scripts.html` guide includes callout boxes wherever the steps differ between versions.

| | Unity 5 | Unity 6 |
|---|---|---|
| **Script editor** | MonoDevelop | Visual Studio / VS Code |
| **UI Text** | `GameObject > UI > Text` | `GameObject > UI > Legacy > Text` |
| **Input System** | Input Manager only | May need to set Active Input Handling to *Input Manager (Old)* |
| **New project template** | Select "3D" | Select **3D (Built-In Render Pipeline)** — not "Universal 3D" |
| **Render pipeline** | Built-in | Built-in (if above template used) |

> **Important:** The reference project in `Collect Coins/` was built with Unity 6 (`6000.3.6f1`). It cannot be opened directly in Unity 5. Students build their own project from scratch during class.

---

## Scripts

All four scripts are in `Collect Coins/Assets/`. They are also available in `scripts.html` with setup instructions.

| Script | Purpose |
|---|---|
| `Movement.cs` | WASD/arrow key movement + spacebar jump with ground detection |
| `Coin.cs` | Coin rotation + trigger detection + score call on player contact |
| `ScoreManager.cs` | Static score counter, UI text update, win condition check |
| `MenuToggle.cs` | Press M to show/hide a UI panel |

---

## Known Issues & Differences from Slide Deck

- The slide deck screenshots show the **Unity 6** interface. Students on Unity 5 will see a slightly different layout — functionality is the same.
- The slide deck's Coin script uses `FindObjectsByType` (Unity 2022.2+ only). The corrected version in `scripts.html` uses `FindObjectsOfType` which works in Unity 5 and 6.
- The reference project depends on the **Universal Render Pipeline (URP)** and **New Input System** packages. These are Unity 6 features not available in Unity 5. Students building from scratch using `scripts.html` avoid these dependencies entirely.

---

## Asset Note

The `ExplosionsUAS` audio asset pack is excluded from this repository. It is a Unity Asset Store package and redistribution may violate the Asset Store EULA. The class project does not require it.

---

## Next Steps for Students

- [Unity Learn](https://learn.unity.com) — free official tutorials
- [Unity Certified User](https://unity.com/products/unity-certifications) — beginner certification
- [Unity Asset Store](https://assetstore.unity.com) — free and paid assets

---

*Olympic College — Game Development Workshop*
