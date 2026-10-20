# 🧩 Tetris Blast - Technical Documentation

## Overview

Tetris Blast is a polished block puzzle game developed in Unity.

The primary goal of the project was not only recreating the gameplay loop, but also building a clean, modular and scalable architecture suitable for future expansion in limited time.

---

# Core Features

## Gameplay

- 8x8 Board
- Drag & Drop Pieces
- Tap to Rotate
- Line Detection
- Line Clearing
- Score System
- Best Score
- Shuffle System (3 uses)
- Game Over Detection
- Responsive UI
- Animated Feedback
- Floating Score
- UI Effects

---

# Architecture

The project follows an event-driven architecture.

Instead of tightly coupling gameplay systems together, independent managers communicate through a lightweight Event Bus.

```

```
                Piece
                  │
                  ▼
         PiecePlacedEvent
                  │
     ┌────────────┼─────────────┐
     ▼            ▼             ▼
BoardCoordinator ScoreManager UIFeedbackManager
     │
     ▼
LineDetector
     │
     ▼
GameOver
```

Advantages

- Low coupling
- High maintainability
- Easy feature extension
- Better separation of concerns

---

# Gameplay Flow

```
Player Drags Piece

↓

Can Place?

↓

Occupy Tiles

↓

PiecePlacedEvent

↓

Line Detection

↓

Clear Lines

↓

Update Score

↓

Floating Feedback

↓

Check Game Over

↓

Spawn New Piece
```

---

# Board System

The board consists of an 8x8 grid.

Each cell stores its own occupancy state.

```
Tile
├── Occupied
├── Image
└── Coordinate
```

The board exposes a simple API.

```csharp
GetTile(x, y)
```

This allows gameplay systems to remain independent from UI hierarchy.

---

# Piece System

Each piece contains

- Visual Blocks
- Shape Data
- Rotation State

Pieces support

- Dragging
- Rotation
- Placement Validation

Rotations are handled independently from the board.

---

# Object Pooling

Pieces are never instantiated during gameplay.

Instead,

```
Pool

↓

Get Piece

↓

Use

↓

Release

↓

Reuse
```

Benefits

- No runtime allocations
- Stable performance
- Reduced garbage collection

---

# Event Bus

The project uses a lightweight Event Bus.

Current events include

- GameStartedEvent
- PiecePlacedEvent
- LinesClearedEvent
- ShuffleEvent
- GameOverEvent

Example

```csharp
EventBus.Publish(new PiecePlacedEvent(piece));
```

```csharp
EventBus.Subscribe<PiecePlacedEvent>(OnPiecePlaced);
```

Advantages

- Decoupled systems
- Better scalability
- Easy debugging

---

# Managers

## BoardCoordinator

Responsible for

- Piece placement flow
- Line detection
- Game over detection

---

## ScoreManager

Responsible for

- Score calculation
- Best score
- UI updates

---

## UIFeedbackManager

Responsible for

- Floating score
- Gameplay shake
- Feedback text
- Future visual effects

---

## ShuffleManager

Responsible for

- Shuffle count
- Piece regeneration

---

# Animation System

Animations are implemented using DOTween.

Current animations

- Piece Spawn
- Piece Return
- Piece Rotation
- Tile Clear
- Floating Feedback
- Gameplay Shake

Animations are kept independent from gameplay logic.

---

# Responsive UI

The game supports different mobile aspect ratios.

Canvas Scaler

```
Scale With Screen Size
Reference Resolution

1080 x 1920
```

Gameplay layout adapts to different screen sizes while preserving gameplay proportions.

---

# Performance Considerations

Implemented

- Object Pooling
- Cached References
- Event Driven Communication
- Lightweight Data Structures

Avoided

- Runtime Instantiation
- Find calls during gameplay
- Per-frame allocations

---

# Folder Structure

```
Scripts

Board/
    BoardCoordinator
    BoardView
    Tile
    LineDetector

Piece/
    Piece
    PieceDrag
    PiecePool
    PieceGenerator
    PieceTray

Managers/
    ScoreManager
    ShuffleManager
    UIFeedbackManager

Events/
    EventBus
    Events

Utilities/

UI/
```

---

# Future Improvements

Potential additions

- Combo System
- Particles
- Haptic Feedback
- Sound Manager
- Save System
- Daily Rewards
- Themes
- More Piece Types

---

# Design Philosophy

The project was designed with the following principles in mind.

- Simplicity over complexity.
- Event-driven communication instead of direct references.
- Reusable systems whenever possible.
- Clear separation between gameplay and presentation.
- Modular architecture for future scalability.

The result is a maintainable codebase that allows new gameplay features to be added with minimal impact on existing systems.


## Reliability fixes and validation

- Each turn resolves in order: placement score, distinct completed lines/cells,
  combo score, tray consumption/refill, clear animation completion, move/recovery check.
- Placement awards 10 points per block; clears award 20 per unique cell;
  successful clears award an additional 100 times the current combo count.
  A crossing row and column count as two lines and 15 cells on the 8x8 board.
- The final score and best combo remain available on the result screen. Starting
  or retrying resets the board, tray, combo, boosters, previews and pending animations.
- With no legal piece move, remaining bombs or shuffles keep the game playable.
  A recovery hint appears; game over follows only when no move or recovery remains.
  Dropping a bomb on empty cells does not consume it.
- Shape selection happens in PieceGenerator, independently of per-shape object pools.
  Pooled pieces reset both logical and visual rotation and pointer state.
- Placement and bomb previews use grid coordinates without allocating raycast data
  each frame. Repeated previews do not accumulate duplicate tiles.
- Ads wait for initialization, load once, show only when ready and retry failures
  with backoff. Ads unavailable at game over are skipped, never shown later unexpectedly.
  The first two completed runs in each session have no forced ads; later ready ads
  have a minimum 180-second cooldown. SDK test mode is unchanged.
- Static event listeners are removed on destruction and reset on play-mode startup.

The editor-only scene validation harness exercises real prefabs and managers in
Play Mode, including every shape/rotation, actual line clears, recovery exhaustion,
20 successive retries, interrupted drags, pool reuse and ad lifecycle failures.
Ad lifecycle assertions use a fake client. Score assertions use a separate temporary
PlayerPrefs key. This does not replace physical-device touch or live-network ad QA.

Run with the project's Unity 2023.1.22f1 editor (do not add `-quit`):

```sh
Unity -batchmode -projectPath /absolute/path/to/BlockBlast \
  -executeMethod BlockBlastValidation.Run \
  -logFile /tmp/blockblast-validation.log
```

The harness exits with status 0 on success and 1 on failure; its assertion report
is written to `/tmp/blockblast-validation-results.txt`.


## Visual, control and audio polish

The saved `Assets/Scenes/GameScene.unity` now includes a consistent navy/blue UI,
rounded shaded blocks, new landing and result screens, a persistent combo indicator,
and safe-area-aware portrait layout. `PolishLayout` fits the 1080x1920 content frame
inside the available space, including shorter screens.

- Tap a tray piece to rotate; drag it to place. Touch dragging lifts the piece
  above the finger. The former hold-to-rotate gesture is removed.
- Valid placements tint their target cells; any rows/columns that would be cleared
  are highlighted before release, without changing board occupancy.
- Line clears emit radial shards, a blue-white light strip along each completed
  row/column, and expanding rings. Multiple lines and higher combos strengthen the
  light effect. Blocks flash and pop before clearing.
- Bombs emit two expanding shockwaves, a warm glow and a denser spark burst, with
  stronger board shake. All effects reuse 320 particle data slots rendered by one UI mesh and a shared
  texture atlas on a separate Canvas. Effects never block pointer input and reset
  immediately on restart or game over.
- Score increments count up and buttons depress.
- Sound effects were synthesized specifically for this project, without external
  recordings. The speaker icon toggles sound effects and saves the preference.
  There is no music playback or music control. Rebuild WAV files with
  `python3 Tools/generate_polish_audio.py`.
- Sound, shuffle, bomb and restart controls use scalable vector icons. Booster
  counts stay in separate badges. Only the bomb icon follows the pointer during
  dragging; its button and count stay fixed, and interrupted drags restore the icon.
- Outfit Medium provides a consistent geometric typeface, including Turkish glyphs.
  The prebuilt static SDF atlas is included. Font source: [Outfit](https://github.com/Outfitio/Outfit-Fonts),
  licensed under the SIL OFL in `Assets/Fonts/Outfit/OFL.txt`.
- Starting a new game from the HUD requires confirmation.
- The first two completed runs in a session do not show forced ads; later ads must
  be ready and at least 180 seconds apart.

`Artifacts/Polish` contains actual Unity renders of a sample board, menu and results
at 540x960, plus shorter/taller layout captures and the latest validation report.
The scene-based validation covers tap rotation, line preview cleanup, audio
assignments, persistent settings, icon-only bomb dragging and restart cancellation.
See `Artifacts/Polish/validation.txt` for the latest assertion count.
Physical-device touch feel, speaker balance and live ad delivery still need device QA.

`PolishPreview.Run` renders the preview set into `/tmp/blockblast-*.png` using the
same batch invocation pattern as the validation harness. `PolishSceneBuilder` is
an editor authoring utility; the finished scene and assets are already saved and
no generation step is needed to play the game. `BluePolishRevision.Apply` authors
the blue theme, icon controls and Outfit font on top of that base scene.

VFX captures: `Artifacts/Polish/bomb-vfx.png` and `line-vfx.png`. These capture
the live effect renderer 0.12 seconds into representative bursts.

## Mobile performance

- Android/iOS target 60 FPS and use the full-resolution Low quality preset, which
  disables 3D shadows and extra lighting without reducing UI texture resolution.
  The OS, display refresh rate and device load still determine achieved frame rate.
- VFX use one `BurstGraphic`, one atlas and one child Canvas, replacing 320 animated
  Images/RectTransforms. Particle count and shockwaves are retained. The separate
  Canvas isolates effect geometry changes from the main UI, and idle effects skip
  simulation entirely. The atlas releases its CPU pixel copy after upload.
- Board tiles are excluded from UI raycasts; placement uses board coordinates.
  Drag previews skip recalculation while the piece's world matrix is unchanged.
- Line detection reuses a caller-owned buffer; rotation checks iterate arrays
  directly. Score count-up uses a reusable character buffer instead of a new
  formatted string every frame.

The same warmed Editor CPU probe (240 simulated frames, one bomb every 20 frames,
with forced Canvas rebuilds) measured **266.03 ms before / 35.88 ms after**, with
**0 managed bytes allocated** in both timed loops. Effect Graphics and child
Transforms dropped from **320 to 1**. This is a single-run Editor comparison,
not total game frame time, GPU timing or measured phone FPS. Raw reports are in
`Artifacts/Performance/baseline.txt` and `optimized.txt`; the latter includes
298 passing checks. The probe runs as part of `BlockBlastValidation.Run`.

Physical-device validation remains: profile Android/iOS development builds during
repeated bombs and crossing-line clears, check CPU/GPU frame time and allocations,
and test sustained play for heat/battery usage plus resume and orientation changes.
