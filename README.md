# ⚡ Don't Touch

A 2D casual reflex/obstacle-avoidance game built in Unity, focused on tight timing and escalating difficulty.

**📱 [Download APK](https://drive.google.com/file/d/1OzAm3WiZQ_H2kadmYSQPhOrdTSPAWJtp)** · **📺 [Watch Demo](https://youtu.be/wlITw31o29g)**

---

## About

The player orbits a fixed center point and taps to reverse direction, weaving between rotating obstacles without touching them. Speed and obstacle behavior escalate the longer you survive, testing reflexes and timing.

## Features

- **Orbit-based movement** — player rotates around a fixed pivot using trigonometry, reversing direction on tap
- **Progressive difficulty** — both player and obstacle rotation speed increase at timed intervals
- **Randomized obstacle behavior** — obstacles periodically re-roll rotation duration and direction, with increasing chance to reverse over time
- **Score tracking & game state management** (Menu → Playing → Game Over)
- **Audio & volume settings**

## Tech Highlights

| Concept | Where it's used |
|---|---|
| **Trigonometric motion (no Rigidbody)** | Player position computed each `FixedUpdate` via `Mathf.Cos`/`Mathf.Sin` around a center transform — a fully "kinematic by hand" approach since no physics forces are needed |
| **Pivot-based rotation for obstacles** | `Obs.cs` rotates its **parent transform**, not itself, so multiple obstacles orbit a shared pivot naturally |
| **Difficulty scaling over time** | Both `Player` and `Obs` independently ramp their rotation speed and direction-change probability on a timer, without a central "difficulty manager" |
| **Trigger-based collision** | `OnTriggerEnter2D` on the player detects obstacle contact and triggers game over — no physical collision response needed |
| **Singleton managers** | `AudioManager.Instance`, `GameManager.Instance` for global access from gameplay scripts |

## Tech Stack

- **Engine:** Unity 6000.0.57f1
- **Language:** C#
- **Physics:** Trigger colliders only (no Rigidbody-driven movement)
- **UI:** TextMesh Pro
- **Target platforms:** Android

## Project Structure

```
Assets/Scripts/
├── Player.cs            # Orbit movement, direction flip, death
├── Obs.cs                 # Obstacle rotation & difficulty scaling
├── Score.cs
├── GameManager.cs
├── MenuManager.cs
└── AudioManager.cs
```

## How to Run

1. Clone the repository
2. Open with **Unity 6000.0.57f1** (or later)
3. Open the main scene and press Play

## Links

- 📱 Android APK: https://drive.google.com/file/d/1OzAm3WiZQ_H2kadmYSQPhOrdTSPAWJtp
- 🎥 Demo video: https://youtu.be/wlITw31o29g

## Author

**Hoàng Hữu Hậu** — [github.com/triph204](https://github.com/triph204)
