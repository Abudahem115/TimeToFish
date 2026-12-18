<p align="center">
  <img src="FishingGame3D_V2/Assets/GolemKin/Fishing/Demo/Texture/TimeToFish_Logo.png" alt="TimeToFish Logo" width="280" />
</p>

# TimeToFish

A **3D fishing game** built with **Unity 6 (`6000.3.11f1`)** and **C#** by **Team_Adapta**.

## Features

- **Core Fishing Loop (`FishingSystem.cs`)** — Cast your line, wait for a bite, and reel in fish using a tap-reeling QTE mechanic with stamina decay and line-break tension.
- **Data-Driven Fish & Bait (`FishData.cs`, `BaitData.cs`)** — `ScriptableObject` definitions for fish species (rarity, stamina, icons, 3D prefabs) and bait types (bite-time modifiers).
- **Adaptive Input System (`GameInputManager.cs`)** — Configurable input bindings for `StartFishing` and `Reel`, supporting custom keyboard `KeyCode` lists and mouse buttons.
- **Daily Goals & Session Tracking (`GoalManager.cs`, `StatsManager.cs`, `SessionData.cs`)** — Tracks daily catch targets, total fish caught, lines broken, fish missed, reel presses, and session duration.
- **UI & Feedback (`GameUIManager.cs`, `InventoryDisplay.cs`, `PopupManager.cs`)** — Catch inventory display, bite/reel popups, rod and bobber animations, and sound effects.

## Tech Stack

- **Engine:** Unity 6 (`6000.3.11f1`)
- **Language:** C#
- **Packages:** Unity Input System (`com.unity.inputsystem`), TextMeshPro, UGUI, Unity Timeline

## Project Structure

```text
TimeToFish/
├── FishingGame3D_V2/               # Unity 6 source project
│   ├── Assets/GolemKin/Fishing/
│   │   ├── Data/                   # Fish & Bait ScriptableObjects
│   │   ├── Demo/                   # 3D models (.fbx), textures, audio, scene
│   │   ├── Editor/                 # Custom editor scripts
│   │   ├── Prefab/                 # Fish, rod, and UI prefabs
│   │   └── Script/                 # Core C# gameplay & UI scripts
│   ├── Packages/manifest.json      # Unity package dependencies
│   └── ProjectSettings/            # Project configuration
├── TimeToFish.exe                  # Compiled Windows build (v0.1)
└── TimeToFish_Data/                # Windows build data
```

## Getting Started

### Play the Windows Build
Run `TimeToFish.exe` directly from the root directory on Windows.

### Open in Unity
1. Open **Unity Hub** and add the `FishingGame3D_V2/` folder.
2. Open the project with **Unity `6000.3.11f1`**.
3. Load the demo scene at `Assets/GolemKin/Fishing/Demo/Scene/Demo.unity` and press **Play**.
