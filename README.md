# CoopPlatformer Game 🎮

A **2D Cooperative Platformer Game** developed using **Unity 6 and C#**.

Two players must work together to collect crystals, activate switches, overcome obstacles, and reach the exit. Each player has a unique role, making cooperation essential to completing the level.

## 🎮 Game Overview

**CoopPlatformer Game** is a local two-player cooperative platformer played on the same computer using one keyboard.

- **Player 1 (Blue):** Collects crystals scattered throughout the level.
- **Player 2 (Orange):** Activates switches to unlock doors and clear the path.
- **Goal:** Collect all crystals and bring both players to the exit.
- **Lose Condition:** If either player touches a hazard or falls into a pit, the level restarts.

The game has no combat and focuses on teamwork, timing, and platforming challenges.

## 🕹️ Controls

| Action | Player 1 (Blue) | Player 2 (Orange) |
|---|---|---|
| Move Left | A | Left Arrow |
| Move Right | D | Right Arrow |
| Jump | W | Up Arrow |
| Activate Switch | — | E |
| Collect Crystals | Touch crystals | — |

**Restart Game:** Press `R` after winning.

## ✨ Features

- Local two-player cooperative gameplay
- Different roles for each player
- 2D movement and jumping
- Tilemap-based platformer level
- Collectible crystals with a UI counter
- Interactive switches and doors
- Hazards and death zones
- Automatic restart after player death
- Win condition requiring both players at the exit
- Smooth camera following Player 1
- Off-screen warning for Player 2
- Idle, running, and jumping sprite animations
- Pixel-art environments and backgrounds
- 1920×1080 game resolution

## 🏆 How to Win

1. Control both players to explore the level.
2. Use Player 1 to collect all crystals.
3. Use Player 2 to activate switches and open locked doors.
4. Avoid spikes, hazards, and falling into pits.
5. Reach the exit with both players after collecting all crystals.

Both players must be inside the exit area to complete the level.

## 📥 Download and Play

### Windows Build

Download the playable game from the latest GitHub release:

[**Download CoopPlatformer Game v1.0**](https://github.com/ndqminhh/CoopPlatformerGame-Code/releases/tag/v1.0)

### Installation

1. Open the release page.
2. Download `CoopPlatformerGame_Build.zip`.
3. Extract the ZIP file.
4. Open the extracted game folder.
5. Double-click the game's `.exe` file.
6. Enjoy the game!

**Note:** Keep the executable and its accompanying Unity data files in the same folder.

## 🛠️ Technologies Used

- **Game Engine:** Unity 6
- **Programming Language:** C#
- **Platform:** Windows
- **Game Type:** 2D Cooperative Platformer
- **Graphics:** Pixel Art
- **Input:** Local keyboard controls
- **Physics:** Unity Rigidbody2D and Collider2D
- **UI:** Unity UI and TextMeshPro

## 📁 Project Structure

```text
CoopPlatformerGame-Code/
├── Assets/
│   ├── Animations/
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Scripts/
│   ├── Sprites/
│   └── Tiles/
├── Packages/
└── ProjectSettings/
```

## 💻 Open the Project in Unity

1. Download or clone this repository.
2. Open Unity Hub.
3. Click **Add → Add project from disk**.
4. Select the downloaded project folder.
5. Open it using a compatible Unity 6 editor.
6. Navigate to `Assets/Scenes/Level1.unity`.
7. Open the scene and press **Play**.

## 🎨 Assets and Credits

Pixel-art environment assets from **Kenney**.

- Website: https://kenney.nl
- Asset Pack: Pixel Platformer
- License: Creative Commons Zero (CC0)

Additional character sprites and animations are used for the two playable characters.

## 📜 License

Kenney assets are provided under the Creative Commons Zero (CC0) license. Third-party character assets remain subject to their respective licenses.

---
