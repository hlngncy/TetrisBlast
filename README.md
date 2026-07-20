# 🧩 Block Blast Clone - Technical Documentation

## Overview

This project is a polished Block Blast style puzzle game developed in Unity.

The primary goal of the project was not only recreating the gameplay loop, but also building a clean, modular and scalable architecture suitable for future expansion in limited time.

---

# Core Features

## Gameplay

- 8x8 Board
- Drag & Drop Pieces
- Hold to Rotate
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
