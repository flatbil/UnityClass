# Class Prep Session Notes
**Date:** March 1, 2026
**Instructor:** William Almond
**Class:** Introduction to Game Development with Unity — Olympic College

---

## What Was Covered in This Session

This document summarizes a prep session reviewing the class materials and identifying issues before the workshop.

---

## Problems Identified from Last Year (May 2025)

- Different Unity versions across lab computers caused project incompatibility
- Every student had to create a Unity account during class, eating significant time
- No consistent text editor — some machines had VS Code, others only Notepad
- Could not install new applications on college computers
- USB file transfer was slow for large files

---

## Lab Environment (This Year)

- **Unity versions:** Mostly Unity 5, some machines likely upgraded to Unity 6 (one year later)
- **Sub-version fragmentation:** Multiple different Unity 5.x sub-versions present
- **Script editor:** Visual Studio Pro installed; may require licenses — MonoDevelop (bundled with Unity 5) is the safe universal fallback
- **Student mix:** OC and non-OC students (non-OC students may not have VS Pro licenses)
- **Unity accounts:** Students can log in
- **File transfer:** USB available but slow — use small files only

---

## Key Decisions Made

### Do Not Distribute the Reference Project
The `Collect Coins` project was built in **Unity 6** (`6000.3.6f1`). Unity 5 cannot open a Unity 6 project. Students build their own project from scratch during class, following along with the instructor.

### Use `scripts.html` for Code Distribution
A single self-contained HTML file containing all 4 scripts with copy buttons and setup instructions. Tiny file size — transfers in under a second even on a slow USB. Works offline in any browser.

### Target the Oldest Input API
All scripts use the legacy `Input.GetAxis` / `Input.GetKeyDown` system, compatible with Unity 5 through Unity 6. No dependency on the new Input System package.

### Use Legacy UI Text (not TextMesh Pro)
`UnityEngine.UI.Text` works in both Unity 5 and Unity 6. TMP is Unity 6 preferred but not available in Unity 5. Instructions in `scripts.html` direct Unity 6 students to `GameObject > UI > Legacy > Text`.

---

## Bugs Found and Fixed (vs. Original Project)

| Location | Bug | Fix Applied |
|---|---|---|
| `Coin.cs` line 10 | `FindObjectsByType` — Unity 2022.2+ only, crashes on Unity 5 | Changed to `FindObjectsOfType` |
| `Movement.cs` | `isGrounded` declared but never checked before jump — player can jump infinitely | Added `&& isGrounded` to jump condition + `OnCollisionEnter` to reset on landing |
| `ScoreManager.cs` | `using TMPro;` — TextMesh Pro not available in Unity 5, causes compile error | Removed unused `using TMPro;` |
| `ScoreManager.cs` | `public static int score` persists between Play sessions — score carries over | Added `score = 0` in `Start()` |
| `ScoreManager.cs` | Win text not hidden on Start — could flash immediately | Added `winText.SetActive(false)` in `Start()` |
| `ScoreManager.cs` | Win condition `score >= 1` — triggers after one coin | Left at 1 for demo; instructor should change to match coin count in scene |

---

## Unity 5 vs Unity 6 Differences (flagged in scripts.html)

| Step | Unity 5 | Unity 6 |
|---|---|---|
| New project template | Select "3D" | Select **3D (Built-In Render Pipeline)** — NOT "Universal 3D" (causes pink/black rendering) |
| Script editor | MonoDevelop (bundled) | Visual Studio or VS Code |
| UI Text creation | `GameObject > UI > Text` | `GameObject > UI > Legacy > Text` (default creates TMP which won't work with our script) |
| Input System | Input Manager only | May need `Edit > Project Settings > Player > Active Input Handling` set to *Input Manager (Old)* |
| Default scene | Main Camera + Directional Light | Adds a "Global Volume" object — students can ignore it |

---

## Most Likely Student Errors (in order of likelihood)

1. **Red compile error, game won't play** — typo or missing semicolon in script
2. **Script won't attach to object** — class name doesn't match filename
3. **Unity 6: Text (TMP) created instead of Legacy Text** — score display errors
4. **Coins don't disappear on touch** — Is Trigger not checked, or Player tag not set
5. **NullReferenceException on coin touch** — ScoreManager Inspector slots not filled
6. **Unity 6: Movement doesn't work** — Input Handling not set to legacy
7. **Everything pink** — Unity 6 URP template used instead of Built-In
8. **Can't jump after first jump** — old script without OnCollisionEnter fix

---

## Pre-Class Checklist

- [ ] Contact IT: confirm exact Unity version on each lab machine
- [ ] Contact IT: confirm MonoDevelop or Visual Studio is available on all machines
- [ ] Pre-load `scripts.html` on USB (single small file, fast transfer)
- [ ] Remind students to create Unity accounts before arriving (or plan 15–20 min at start)
- [ ] Test one lab machine: create a new "3D (Built-In Render Pipeline)" project, attach a script, confirm editor opens
- [ ] Decide final coin count and update `score >= 1` in ScoreManager accordingly

---

## Repository Structure

```
UnityClass/
├── README.md                      # Repo overview and version notes
├── scripts.html                   # Student build guide (open in browser)
├── session-notes.md               # This file
├── Game Dev with Unity 3D.pdf     # Slide deck
├── Game Dev with Unity 3D.pptx   # Editable slides
└── Collect Coins/                 # Reference Unity 6 project
    ├── Assets/
    │   ├── Movement.cs            # Player movement + jump
    │   ├── Coin.cs                # Coin collection + rotation
    │   ├── ScoreManager.cs        # Score tracking + win condition
    │   ├── MenuToggle.cs          # M key menu toggle
    │   └── Scenes/SampleScene.unity
    ├── Packages/manifest.json
    └── ProjectSettings/
```

**Excluded from repo:**
- `Collect Coins/Assets/ExplosionsUAS/` — Unity Asset Store package, redistribution restricted
- `Collect Coins/Library/`, `Logs/`, `Temp/` — auto-generated Unity files
- `extracted_images/` — temporary working files from this session
