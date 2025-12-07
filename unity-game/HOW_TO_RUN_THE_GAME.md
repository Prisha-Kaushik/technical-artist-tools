# How to Run Your Unity Game

## Step 1: Open Project in Unity Editor

1. **Open Unity Hub**
2. **Click "Open"** (or find your project in the list)
3. **Navigate to:** `/Users/prishakaushik`
4. **Select the folder and click "Open"**
5. **Wait for Unity Editor to open** (first time may take a minute to import assets)

---

## Step 2: Create/Open the Scene

### If you haven't created a scene yet:

1. **Create New Scene:**
   - `File > New Scene`
   - Choose **"3D (Built-in Render Pipeline)"** or **"Basic (Built-in Render Pipeline)"**
   - Click **"Create"**

2. **Save the Scene:**
   - `File > Save As`
   - Name it: `Main`
   - Save to: `Assets/Scenes/Main.unity`
   - Click **"Save"**

### If scene already exists:
- Double-click `Main.unity` in `Assets/Scenes/` folder (Project window)

---

## Step 3: Set Up Game Objects (If Not Already Done)

Follow these steps to create your game:

### A. Create Player
1. **Right-click in Hierarchy** → `3D Object > Sphere`
2. **Rename** to "Player"
3. **Tag:** Set Tag to "Player" (dropdown at top of Inspector)
4. **Add Components:**
   - Click "Add Component" → Search "PlayerController" → Add
   - Click "Add Component" → Search "PlayerCollisionHandler" → Add
   - Make sure it has **Rigidbody** component (should auto-add)

### B. Create Enemy Prefab
1. **Right-click in Hierarchy** → `3D Object > Cube`
2. **Rename** to "Enemy"
3. **Tag:** Set Tag to "Enemy"
4. **Add Components:**
   - Click "Add Component" → Search "Enemy" → Add
   - Make sure it has **Rigidbody** (should auto-add)
5. **Create Prefab:**
   - Drag "Enemy" from Hierarchy to `Assets/Prefabs/` folder
   - **Delete** "Enemy" from Hierarchy (keep the prefab)

### C. Create GameManager
1. **Right-click in Hierarchy** → `Create Empty`
2. **Rename** to "GameManager"
3. **Add Component:** Search "GameManager" → Add

### D. Create Enemy Spawner
1. **Right-click in Hierarchy** → `Create Empty`
2. **Rename** to "EnemySpawner"
3. **Position:** Set to (0, 0, 0) in Transform
4. **Add Component:** Search "EnemySpawner" → Add
5. **In Inspector:** Drag the Enemy prefab to "Enemy Prefab" field

### E. Create Particle System Prefab
1. **Right-click in Hierarchy** → `Effects > Particle System`
2. **Rename** to "ParticleCollisionPrefab"
3. **Configure Particle System:**
   - Duration: `1`
   - Start Lifetime: `0.5`
   - Start Speed: `8`
   - Start Size: `1`
   - Start Color: Red or Orange
   - **Uncheck** "Looping"
   - **Check** "Play On Awake"
4. **Create Prefab:**
   - Drag to `Assets/Prefabs/` folder
   - **Delete** from Hierarchy

### F. Create UI Canvas
1. **Right-click in Hierarchy** → `UI > Canvas`
2. **Right-click on Canvas** → `UI > Text - TextMeshPro` (or regular Text)
3. **Rename** Text to "ScoreText"
4. **Position:** Move to top-left or top-center
5. **Set text** to "Score: 0"
6. **Font size:** Make it bigger (24-36)

### G. Link References in GameManager
1. **Select "GameManager"** in Hierarchy
2. **In Inspector:**
   - Drag "ScoreText" to **"Score Text"** field
   - Drag "ParticleCollisionPrefab" to **"Particle Prefab"** field

### H. Add Ground (Optional but Recommended)
1. **Right-click in Hierarchy** → `3D Object > Plane`
2. **Scale:** Set to (5, 1, 5)
3. **Position:** Set to (0, -0.5, 0)

---

## Step 4: Run the Game! 🎮

1. **Save the scene:** Press `Cmd+S` (Mac) or `Ctrl+S` (Windows)

2. **Press the Play Button** ▶️
   - Located at the **top center** of Unity Editor
   - Or press `Ctrl+P` (Windows) / `Cmd+P` (Mac)

3. **Control the Player:**
   - Use **WASD** keys or **Arrow Keys** to move
   - Player (Sphere) should move around

4. **What Should Happen:**
   - Enemies (Cubes) spawn around the spawner
   - Enemies chase the Player
   - When Enemy hits Player → Game Over with particle effect
   - Score text shows "Score: 0  — Game Over"

5. **Stop the Game:**
   - Press the **Play button again** (or `Ctrl+P` / `Cmd+P`)

---

## Troubleshooting

### ❌ Player doesn't move
- Check Player has `Rigidbody` component (not kinematic)
- Check `PlayerController` script is attached
- Check Console for errors

### ❌ No enemies spawning
- Check `EnemySpawner` has Enemy prefab assigned
- Check Console for errors
- Check `EnemySpawner` script is attached

### ❌ "NullReferenceException" errors
- Check all Inspector fields are assigned:
  - GameManager → ScoreText and ParticlePrefab
  - EnemySpawner → EnemyPrefab

### ❌ Scripts showing errors
- Check Console window for compilation errors
- Make sure scripts are in `Assets/Scripts/` folder
- Unity should auto-compile - if not, try `Assets > Reimport All`

### ❌ Can't find Tags
- Go to `Edit > Project Settings > Tags and Layers`
- Add "Player" and "Enemy" tags if missing

---

## Quick Checklist
- [ ] Scene created and saved
- [ ] Player GameObject with scripts attached
- [ ] Enemy prefab created
- [ ] GameManager GameObject with script
- [ ] EnemySpawner GameObject with Enemy prefab assigned
- [ ] Particle System prefab created
- [ ] UI Canvas with ScoreText
- [ ] All references linked in Inspector
- [ ] Press Play!

---

**Ready? Follow steps 1-4 and press Play!** 🚀