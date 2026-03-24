# Scene Setup Guide — Super Mario 2D Platformer

## Unity Version
Recommended: **Unity 2022.3 LTS** or **Unity 6 (6000.x)**

## Required Packages (auto-installed via manifest.json)
| Package | Version |
|---|---|
| Cinemachine | 2.9.7 |
| Input System | 1.7.0 |
| Universal RP (URP) | 14.0.9 |
| TextMeshPro | 3.0.6 |
| 2D Tilemap | built-in |
| 2D Tilemap Extras | 3.1.2 |
| 2D Animation | 9.1.0 |

---

## Scene Hierarchy — Level_01

```
[Scene Root]
├── _GameManagers
│   ├── GameManager          ← GameManager.cs
│   ├── LevelManager         ← LevelManager.cs (assign LevelData SO)
│   ├── AudioManager         ← AudioManager.cs (assign AudioSource for music)
│   ├── ObjectPoolManager    ← ObjectPoolManager.cs (configure pools)
│   ├── SaveSystem           ← SaveSystem.cs
│   └── ParticleManager      ← ParticleManager.cs
│
├── _Camera
│   ├── Main Camera
│   └── CMvcam1              ← CinemachineVirtualCamera
│       └── CameraController.cs (attach here)
│       └── CameraShake.cs
│
├── Environment
│   ├── Grid
│   │   ├── Ground Tilemap   (Layer: Ground, Tag: Ground)
│   │   ├── OneWay Tilemap   (Layer: OneWayPlatform)
│   │   └── Decoration Tilemap (no collider)
│   ├── MovingPlatforms
│   │   └── MovingPlatform_01 ← MovingPlatform.cs
│   └── Checkpoints
│       ├── Checkpoint_01     ← Checkpoint.cs + BoxCollider2D (IsTrigger)
│       └── LevelGoal         ← LevelGoal.cs   + BoxCollider2D (IsTrigger)
│
├── Parallax
│   ├── BG_Sky               ← ParallaxBackground.cs (factor: 0.1)
│   ├── BG_Mountains         ← ParallaxBackground.cs (factor: 0.3)
│   └── BG_Trees             ← ParallaxBackground.cs (factor: 0.5)
│
├── Player
│   └── Player               ← PlayerController.cs, Rigidbody2D, CapsuleCollider2D
│       ├── GroundCheck       (empty transform, placed at feet)
│       ├── WallCheckLeft     (empty transform, placed at left side)
│       ├── WallCheckRight    (empty transform, placed at right side)
│       └── Sprite            ← SpriteRenderer + Animator
│
├── Enemies
│   ├── Goomba_01            ← EnemyController.cs (assign GoombaConfig SO)
│   └── FlyingEnemy_01       ← FlyingEnemy.cs
│
├── Collectibles
│   ├── Coins                (Coin prefabs or spawned by pool)
│   ├── QuestionBlock_01     ← QuestionBlock.cs
│   └── PowerUp_Speed        ← PowerUp.cs (assign SpeedBoostConfig SO)
│
├── Tutorial
│   └── TutorialZone_01      ← TutorialPrompt.cs + BoxCollider2D (IsTrigger)
│
└── UI
    ├── Canvas_HUD           ← HUDController.cs
    │   ├── ScoreText (TMP)
    │   ├── CoinText  (TMP)
    │   ├── TimerText (TMP)
    │   ├── LivesText (TMP)
    │   ├── HeartIcons (Image array)
    │   ├── PowerUpPanel (CanvasGroup)
    │   └── CheckpointPanel (CanvasGroup)
    └── Canvas_Overlays      ← GameOverUI.cs
        ├── GameOverPanel    (CanvasGroup)
        ├── PausePanel       (CanvasGroup)
        └── LevelCompletePanel (CanvasGroup)
```

---

## Player Setup

### Rigidbody2D Settings
| Property | Value |
|---|---|
| Body Type | Dynamic |
| Gravity Scale | 3 |
| Collision Detection | Continuous |
| Interpolate | Interpolate |
| Freeze Rotation Z | ✓ |

### CapsuleCollider2D
- Direction: Vertical
- Resize to match sprite bounds
- Physics Material: `PlayerPhysicsMat` (friction: 0, bounciness: 0)

### Animator Controller — Player
| State | Transitions |
|---|---|
| Idle | Speed > 0.1 → Run |
| Run | Speed < 0.1 → Idle; IsGrounded=false → Fall |
| Jump | VelocityY < 0 → Fall |
| Fall | IsGrounded=true → Land → Idle |
| WallSlide | IsWallSliding=true |
| Hurt | trigger → Idle |
| Die | trigger → (stays) |

---

## Cinemachine Virtual Camera Settings
| Property | Value |
|---|---|
| Body | Framing Transposer |
| Dead Zone Width | 0.1 |
| Soft Zone Width | 0.8 |
| Lookahead Time | 0 (handled by CameraController.cs) |
| Aim | Do Nothing |
| Lens Ortho Size | 5.5 |
| Add Extension | CinemachineConfiner2D (assign level bounds polygon) |

---

## Layer Collision Matrix
| | Default | Ground | Player | Enemy | Collectibles | OneWay |
|---|---|---|---|---|---|---|
| Ground | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ |
| Player | ✓ | ✓ | ✗ | ✓ | ✓ | ✓ |
| Enemy | ✓ | ✓ | ✓ | ✗ | ✗ | ✓ |
| Collectibles | ✗ | ✗ | ✓ | ✗ | ✗ | ✗ |

---

## ScriptableObject Assets to Create

### PlayerStats (Assets/ScriptableObjects/PlayerStats.asset)
```
moveSpeed: 8
acceleration: 50
deceleration: 40
jumpForce: 16
fallGravityMultiplier: 2.8
coyoteTime: 0.12
jumpBufferTime: 0.15
enableDoubleJump: true
maxLives: 3
maxHealth: 2
```

### GoombaConfig (Assets/ScriptableObjects/GoombaConfig.asset)
```
moveSpeed: 2
patrolDistance: 4
detectionRange: 5
maxHealth: 1
scoreValue: 100
dropCoin: false
deathDelay: 0.5
```

### FlyerConfig (Assets/ScriptableObjects/FlyerConfig.asset)
```
moveSpeed: 3
detectionRange: 6
maxHealth: 1
scoreValue: 200
chasePlayer: true
deathDelay: 0.4
```

### SpeedBoostConfig (Assets/ScriptableObjects/SpeedBoostConfig.asset)
```
displayName: Speed Boost
type: Speed
duration: 10
speedBonus: 3
jumpBonus: 0
```

### JumpBoostConfig (Assets/ScriptableObjects/JumpBoostConfig.asset)
```
displayName: Super Jump
type: Jump
duration: 8
speedBonus: 0
jumpBonus: 4
```

### Level_01 Data (Assets/ScriptableObjects/Level_01.asset)
```
levelName: World 1-1
levelIndex: 0
bgmClipName: LevelBGM
timeLimit: 300
levelMin: (-5, -5)
levelMax: (80, 20)
```

---

## Object Pool Configuration (ObjectPoolManager Inspector)
| Tag | Prefab | Pool Size |
|---|---|---|
| Coin | Coin.prefab | 20 |
| Enemy | Goomba.prefab | 10 |
| JumpParticle | JumpVFX.prefab | 8 |
| LandParticle | LandVFX.prefab | 8 |
| EnemyDefeat | EnemyDefeatVFX.prefab | 6 |

---

## Audio Clip Names (must match AudioManager entries)
| Key | Usage |
|---|---|
| Jump | Player jump |
| Coin | Coin collected |
| PowerUp | Power-up collected |
| Hurt | Player damaged |
| Die | Player death |
| EnemyHit | Enemy defeated |
| Checkpoint | Checkpoint reached |
| LevelComplete | Level end |
| ExtraLife | 100-coin bonus life |
| LevelBGM | Background music |

---

## Build Settings (File → Build Settings)
Scenes in order:
1. `Scenes/MainMenu`
2. `Scenes/Level_01`
3. `Scenes/Level_02`  *(future)*

---

## URP 2D Lighting (Optional)
1. Assign `UniversalRenderPipelineAsset_2D` to Graphics settings
2. Add `Light2D` (Global) to scene for ambient fill
3. Add `Light2D` (Point) to player for subtle glow
4. Use `ShadowCaster2D` on solid tilemap for shadows

---

## Performance Tips
- Enable GPU Instancing on all sprite materials
- Sprite Atlas: pack all sprites into one atlas (reduces draw calls)
- Camera Culling Mask: disable invisible layers per camera
- Use `Application.targetFrameRate = 60` (set in GameManager.Awake)
- Object Pooling already implemented for Coins and Enemies
