# Quick Start Guide - Unity Game

## ✅ What's Already Done
- All C# scripts created in `Assets/Scripts/`
- Unity project structure created
- Tags configured (Player, Enemy)
- Project settings initialized

## 🚀 Next Steps

### 1. Install Unity Editor (via Unity Hub)
1. **Unity Hub is now opening** (or open it manually)
2. Go to **"Installs"** tab
3. Click **"Install Editor"**
4. Install **Unity 2022.3 LTS** or **Unity 2023.3 LTS** (recommended)
5. Wait for installation to complete

### 2. Open This Project in Unity
1. In Unity Hub, click **"Open"**
2. Navigate to: `/Users/prishakaushik`
3. Click **"Open"** or **"Add"**
4. Unity Editor will open (may take a minute on first launch)

### 3. Create the Scene
Once Unity Editor opens:

1. **Create New Scene:**
   - `File > New Scene`
   - Choose **"3D (Built-in Render Pipeline)"** or **"Basic (Built-in Render Pipeline)"**
   - Save: `File > Save As`
   - Save to: `Assets/Scenes/Main.unity`

2. **Set Up Player:**
   - Right-click in Hierarchy → `3D Object > Sphere`
   - Rename to "Player"
   - In Inspector, set Tag to "Player"
   - Add Component: `Rigidbody` (if not already there)
   - Add Component: Search for "PlayerController" → Add
   - Add Component: Search for "PlayerCollisionHandler" → Add

3. **Create Enemy Prefab:**
   - Right-click in Hierarchy → `3D Object > Cube`
   - Rename to "Enemy"
   - In Inspector, set Tag to "Enemy"
   - Add Component: `Rigidbody` (not kinematic)
   - Add Component: Search for "Enemy" → Add
   - Drag "Enemy" from Hierarchy to `Assets/Prefabs/` folder to create prefab
   - Delete "Enemy" from Hierarchy (keep the prefab)

4. **Set Up GameManager:**
   - Right-click in Hierarchy → `Create Empty`
   - Rename to "GameManager"
   - Add Component: Search for "GameManager" → Add
   - Leave Inspector fields empty for now (we'll fill them after creating UI)

5. **Set Up Enemy Spawner:**
   - Right-click in Hierarchy → `Create Empty`
   - Rename to "EnemySpawner"
   - Position at (0, 0, 0)
   - Add Component: Search for "EnemySpawner" → Add
   - In Inspector, drag the Enemy prefab to "Enemy Prefab" field

6. **Create Particle System Prefab:**
   - Right-click in Hierarchy → `Effects > Particle System`
   - Rename to "ParticleCollisionPrefab"
   - In Inspector, configure:
     - Duration: 1
     - Start Lifetime: 0.5
     - Start Speed: 8
     - Start Size: 1
     - Start Color: Red/Orange
     - Looping: OFF
     - Play On Awake: ON
   - Drag to `Assets/Prefabs/` to create prefab
   - Delete from Hierarchy

7. **Create UI:**
   - Right-click in Hierarchy → `UI > Canvas`
   - Right-click on Canvas → `UI > Text - TextMeshPro` (or regular Text if TextMeshPro isn't available)
   - Rename Text to "ScoreText"
   - Position at top-center or top-left
   - Set text to "Score: 0"
   - Make font size larger (24-36)

8. **Link Everything in GameManager:**
   - Select "GameManager" in Hierarchy
   - In Inspector:
     - Drag "ScoreText" to "Score Text" field
     - Drag "ParticleCollisionPrefab" to "Particle Prefab" field

9. **Add Ground (Optional):**
   - Right-click in Hierarchy → `3D Object > Plane`
   - Scale to (5, 1, 5) for larger play area
   - Position at (0, -0.5, 0)

### 4. Play the Game! 🎮

1. **Save the scene:** `File > Save` (or Cmd+S)
2. **Press Play Button** ▶️ (top center of Unity)
3. **Use WASD or Arrow Keys** to move the Player
4. **Watch enemies spawn and chase you!**
5. **Press Play again** to stop

## 📝 Notes
- All scripts are ready and compiled
- Tags "Player" and "Enemy" are already configured
- If you see any errors in the Console, check that all references are assigned in Inspector

## 🐛 Troubleshooting
- **Scripts not showing?** Unity auto-compiles. Check Console for errors.
- **Player doesn't move?** Make sure Rigidbody is NOT kinematic.
- **Enemies don't spawn?** Make sure Enemy Prefab is assigned in EnemySpawner.
- **Game Over doesn't work?** Make sure ScoreText and ParticlePrefab are linked in GameManager.

Enjoy your game! 🎉