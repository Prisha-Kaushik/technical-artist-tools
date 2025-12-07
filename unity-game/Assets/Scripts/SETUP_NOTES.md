# Unity Game Setup Notes

## Scripts Created
All scripts have been created in `Assets/Scripts/`:
- ✅ PlayerController.cs
- ✅ EnemySpawner.cs
- ✅ Enemy.cs
- ✅ GameManager.cs
- ✅ PlayerCollisionHandler.cs

## Unity Editor Setup Steps

### 1. Create Main Scene
- Create new scene: `File > New Scene > 3D Template`
- Save as `Main.unity` in `Assets/Scenes/`

### 2. Create Player Object
- Create GameObject: `GameObject > 3D Object > Sphere`
- Rename to "Player"
- Tag: Set tag to "Player" (create if doesn't exist)
- Add Components:
  - Rigidbody (non-kinematic)
  - PlayerController.cs
  - PlayerCollisionHandler.cs
- Add Collider (Sphere Collider should already be present)

### 3. Create Enemy Prefab
- Create GameObject: `GameObject > 3D Object > Cube`
- Rename to "Enemy"
- Tag: Set tag to "Enemy" (create if doesn't exist)
- Add Components:
  - Rigidbody (non-kinematic, not frozen)
  - Enemy.cs
  - Collider (Box Collider should already be present)
- Drag to Project window to create prefab: `Assets/Prefabs/Enemy.prefab`
- Delete the cube from the scene (keep the prefab)

### 4. Create GameManager Object
- Create GameObject: `GameObject > Create Empty`
- Rename to "GameManager"
- Add Component: GameManager.cs

### 5. Create Particle System Prefab
- Create GameObject: `GameObject > Effects > Particle System`
- Rename to "ParticleCollisionPrefab"
- Configure Particle System:
  - Duration: 1-2 seconds
  - Start Lifetime: 0.5-1 second
  - Start Speed: 5-10
  - Start Size: 0.5-1
  - Start Color: Red/Orange (for explosion effect)
  - Play On Awake: Enabled
  - Looping: Disabled
- Drag to Project window to create prefab: `Assets/Prefabs/ParticleCollisionPrefab.prefab`
- Delete from scene (keep the prefab)

### 6. Setup Enemy Spawner
- Create GameObject: `GameObject > Create Empty`
- Rename to "EnemySpawner"
- Position: Center of the scene (0, 0, 0)
- Add Component: EnemySpawner.cs
- In Inspector, assign:
  - Enemy Prefab: Drag Enemy prefab here
  - Spawn Interval: 1.0
  - Spawn Radius: 12
  - Max Enemies: 30

### 7. Setup UI Canvas
- Create UI: `GameObject > UI > Canvas`
- Create Text: `GameObject > UI > Text`
- Rename Text to "ScoreText"
- Position: Top-left or center-top
- Set text to "Score: 0"
- In GameManager Inspector:
  - Assign ScoreText: Drag the Text component here
  - Assign Particle Prefab: Drag ParticleCollisionPrefab here

### 8. Create Ground Plane (Optional)
- Create GameObject: `GameObject > 3D Object > Plane`
- Scale: (5, 1, 5) for a larger play area
- Position: (0, -0.5, 0)

### 9. Tags Setup
Make sure these tags exist:
- "Player" (assign to Player GameObject)
- "Enemy" (assign to Enemy prefab)

To create tags: `Edit > Project Settings > Tags and Layers`

## Testing
- Press Play
- Use WASD or Arrow Keys to move the Player
- Enemies should spawn and chase the Player
- Collision with Enemy triggers game over with particle effect

## Notes
- Player movement uses Rigidbody physics with MovePosition
- Enemies spawn in a radius around the spawner
- Game over slows time to 50% speed
- Score system is ready (call GameManager.Instance.AddScore(amount) when needed)