# Super Mario — 2D Platformer (Unity C#)

A polished, production-quality 2D platformer inspired by Super Mario Bros, built with **Unity 2022.3 LTS** and modern Unity best practices.

---

## Project Structure

```
Assets/
├── Scripts/
│   ├── Player/
│   │   ├── PlayerController.cs     — Full movement, jump, wall-slide, damage, power-ups
│   │   └── PlayerStats.cs          — ScriptableObject: all tunable player values
│   ├── Enemy/
│   │   ├── EnemyController.cs      — Goomba-style patrol + stomp-to-kill AI
│   │   ├── EnemyConfig.cs          — ScriptableObject: speed, health, score, etc.
│   │   └── FlyingEnemy.cs          — Second enemy type: dives at player from above
│   ├── Camera/
│   │   └── CameraController.cs     — Cinemachine look-ahead driver
│   ├── Game/
│   │   ├── GameManager.cs          — Score, lives, pause, level flow
│   │   ├── LevelManager.cs         — Spawn, death plane, level start/end
│   │   ├── LevelData.cs            — ScriptableObject: level name, BGM, bounds
│   │   ├── SaveSystem.cs           — JSON save/load via PlayerPrefs
│   │   └── ObjectPoolManager.cs    — Generic object pool (coins, enemies, VFX)
│   ├── Collectibles/
│   │   ├── Coin.cs                 — Bobbing coin, pool-aware
│   │   ├── PowerUp.cs              — Slide-out power-up item
│   │   ├── PowerUpConfig.cs        — ScriptableObject: speed/jump boost config
│   │   └── QuestionBlock.cs        — "?" block, bump animation, spawns coin/power-up
│   ├── Events/
│   │   └── GameEvents.cs           — Static event bus (decoupled game-wide events)
│   ├── Effects/
│   │   ├── CameraShake.cs          — Cinemachine noise-based camera shake
│   │   └── ParticleManager.cs      — Pooled one-shot particle effects
│   ├── Platforms/
│   │   ├── MovingPlatform.cs       — PingPong/Loop/Linear moving platform + player carry
│   │   ├── Checkpoint.cs           — Activatable checkpoint flag
│   │   └── LevelGoal.cs            — End-of-level trigger
│   ├── Parallax/
│   │   └── ParallaxBackground.cs   — Infinite parallax scrolling layers
│   └── UI/
│       ├── HUDController.cs        — Score, coins, timer, lives, power-up & checkpoint notifs
│       ├── GameOverUI.cs           — Game Over / Pause / Level Complete panels
│       ├── MainMenuUI.cs           — Main menu with settings (volume sliders)
│       └── TutorialPrompt.cs       — Zone-triggered onboarding tooltips
├── ScriptableObjects/              — (create in Unity via right-click → Create → SuperMario/…)
├── Prefabs/                        — Player, Enemy, Coin, PowerUp, VFX prefabs
├── Scenes/
│   ├── MainMenu
│   └── Level_01
├── Tilemaps/                       — Tile palette assets
├── Audio/                          — AudioClip files (.wav/.mp3)
└── Animations/                     — Animator controllers & animation clips
Packages/
└── manifest.json                   — Auto-installs all required Unity packages
ProjectSettings/
├── ProjectSettings.asset           — Target FPS 60, app ID, etc.
├── TagManager.asset                — Player/Enemy/Ground tags & layers
└── Physics2DSettings.asset         — Gravity: -20, continuous collision
SCENE_SETUP.md                      — Full Inspector wiring guide
```

---

## Core Features

### Player Controller (`PlayerController.cs`)
- Smooth acceleration/deceleration on ground and in air
- Variable-height jump (hold for higher, release to cut)
- **Coyote time** (0.12s) + **jump buffering** (0.15s)
- **Double jump** (toggle via `PlayerStats.enableDoubleJump`)
- **Wall slide** with wall jump
- Custom gravity multipliers for snappy arcs (no floatiness)
- Invincibility frames with sprite flicker on damage
- Power-up system (speed boost, jump boost, shield)

### Enemy AI
| Type | Behavior |
|---|---|
| `EnemyController` (Goomba) | Patrol with edge/wall detection, stomp-to-kill |
| `FlyingEnemy` | Vertical patrol, dives at player when detected |

### Camera (`CameraController.cs` + Cinemachine)
- Smooth follow with **Cinemachine FramingTransposer**
- **Look-ahead** based on player velocity direction
- Level-bounds clamping via **CinemachineConfiner2D**
- **Camera shake** on landing and impact

### Level Design
- Unity **Tilemap** with Ground + OneWay + Decoration layers
- Moving platforms (PingPong, Loop, Linear modes)
- Question blocks with coin/power-up reveals
- Checkpoints + level goal trigger

### Audio & Juice
- Pooled `AudioSource` array (8 simultaneous SFX)
- Separate music source with cross-fade support
- Camera shake via Cinemachine noise
- Particle effects: jump, land, enemy defeat, coin collect

### Architecture
- **ScriptableObjects**: PlayerStats, EnemyConfig, PowerUpConfig, LevelData
- **Static Event Bus** (`GameEvents.cs`) — fully decoupled systems
- **Object Pool** for coins, enemies, VFX
- **Save/Load** via `PlayerPrefs` + JSON

---

## Quick Start

1. Open project in **Unity 2022.3+**
2. Let Package Manager resolve dependencies (Cinemachine, URP, TMP, etc.)
3. Open `Scenes/Level_01`
4. Follow **`SCENE_SETUP.md`** to wire up the scene hierarchy
5. Create ScriptableObject assets (right-click → Create → SuperMario/…)
6. Hit Play

---

## Controls
| Action | Keyboard | Gamepad |
|---|---|---|
| Move | A / D or ← → | Left Stick |
| Jump | Space | A / Cross |
| Jump (hold) | Hold Space | Hold A |
| Pause | Escape | Start |

---

## Optional Advanced Features
- **Parallax**: attach `ParallaxBackground.cs` to background layers, set factor
- **URP 2D Lights**: use `Light2D` (Global + Point) + `ShadowCaster2D` on tilemap
- **Checkpoints**: place `Checkpoint.cs` prefabs with trigger colliders
- **Moving Platforms**: configure waypoints in Inspector
