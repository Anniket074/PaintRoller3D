# Paint Roller 3D

A casual 3D puzzle game: roll the ball across the maze and paint every road tile to complete the level. Built as a standalone Unity project.

![Gameplay](docs/gameplay.png)

## Gameplay

- Swipe in one of four directions (up/down/left/right) to roll the ball.
- The ball rolls until it hits a wall, painting every road tile it passes.
- Complete a level by painting **all** road tiles.
- Progress is saved automatically; 5 levels total, with a completion screen at the end.
- In-game settings panel (sound toggle), restart-with-progress-reset, and an end-game panel.

![Level Select](docs/level-select.png)

## Technical details

| Item | Value |
|---|---|
| Engine | Unity 6000.4.8f1 |
| Render pipeline | Built-in (URP migration-ready) |
| Scripting backend | Mono (IL2CPP optional) |
| Target platforms | Windows (Standalone), Android (AAB) |
| Screen orientation | Portrait (9:16 design, 720×1280 reference) |
| Save system | `PlayerPrefs` (per-level index + audio toggle) |

### Architecture

- **`LevelManager`** generates the maze procedurally at runtime from a `Texture2D` heightmap: white pixels spawn wall tiles, black pixels spawn road tiles. The ball's start tile is the first road tile in scan order.
- **`BallMovemant`** uses `Physics.RaycastAll` along the swipe direction, sorts hits by distance, and moves the ball with `DOTween` (`Ease.OutExpo`). Road tiles along the path are collected and painted.
- **`BallRoadPainet`** tracks painted tiles and notifies `GM_Roller_Splat` of progress.
- **`GM_Roller_Splat`** is the level/game manager: progress bar (`DOFillAmount`), level-complete UI, win FX (`ParticleSystem`), scene reload with a `PaintRollerMainMenu.AutoStartAfterReload` flag so gameplay resumes without showing the menu.
- **`PaintRollerMainMenu`** builds its entire UI procedurally at runtime (canvas, buttons, level cards, settings, end panel) and adapts to portrait safe areas.
- **`PaintRollerPortraitAdapter`** scales the UI from a 720×1280 reference and keeps the camera framed on tall/narrow phones.
- **`AudioManager`** is a singleton with a `Sound[]` array; clips are played by name (move, win, game-over, click, etc.).
- **`PaintRollerLevelPalette`** / **`PaintRollerLighting`** / **`PaintRollerCameraFit`** handle per-level color palettes, lighting, and camera framing.
- **`SwipeListener`** (GG.Infrastructure) converts touch input into directional swipe events.

### Folder layout

```
Assets/
  Core/            # Skybox shader/material, auto-shot helper
  Editor/          # BuildPaintRoller.cs (Windows build menu)
  PaintRoller/
    Games/PaintRoller/
      Animaton_Clips/
      Materials/
      Models/
      Prefabs/
      Scene/       # PaintRoller.unity, PaintRoller_Complete.unity
      Scripts/     # Gameplay + UI + managers
      Sprites/     # Level textures (Level0..29)
      SwipeController/
  Plugins/         # DOTween, TextMesh Pro
ProjectSettings/
docs/              # Screenshots
```

### Controls

| Input | Action |
|---|---|
| Swipe up/down/left/right | Roll the ball |
| Settings button | Open/close settings panel |
| Sound toggle | Mute/unmute audio |
| Restart | Reset progress and reload |

![Settings](docs/settings.png)

## How to open

1. Open the project in Unity Hub with **Unity 6000.4.8f1**.
2. Open scene `Assets/PaintRoller/Games/PaintRoller/Scene/PaintRoller.unity`.
3. Press Play.

## Build

- **Editor menu:** `PaintRoller → Build Windows` produces `Builds/Windows/PaintRoller3D/PaintRoller3D.exe`.
- **Unity Build Settings:** File → Build Settings, add `PaintRoller.unity`, choose target (Standalone Windows 64 / Android), Build.

## Author

Anniket