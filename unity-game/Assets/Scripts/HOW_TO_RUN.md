# How to Run the Unity Game

## Prerequisites
1. **Install Unity Hub** (if not already installed)
   - Download from: https://unity.com/download
   - Install Unity Hub first, then use it to install Unity Editor

2. **Install Unity Editor**
   - Open Unity Hub
   - Go to "Installs" tab
   - Click "Install Editor"
   - Install Unity 2021.3 LTS or newer (recommended: 2022.3 LTS or 2023.3 LTS)

## Step 1: Create/Open Unity Project

### Option A: Create New Project (Recommended)
1. Open **Unity Hub**
2. Click **"New Project"**
3. Select **"3D (Built-in Render Pipeline)"** template (or **"3D Core"** for newer versions)
4. Name your project (e.g., "UnityGame")
5. Choose a location to save it
6. Click **"Create Project"**

### Option B: Open Existing Project
If you already have a Unity project:
1. In Unity Hub, click **"Open"**
2. Navigate to your project folder
3. If no project exists, use Option A instead

## Step 2: Copy Scripts to Unity Project

1. **Copy the Scripts folder:**
   - The scripts are currently in: `/Users/prishakaushik/Assets/Scripts/`
   - Copy the entire `Scripts` folder to your Unity project's `Assets` folder
   - Or if your Unity project is at `/Users/prishakaushik/`, the scripts are already in place!

2. **Verify in Unity:**
   - In Unity Editor, you should see the Scripts folder in the Project window
   - All 5 scripts should appear there

## Step 3: Set Up the Scene

Follow the instructions in `SETUP_NOTES.md` to:
1. Create the Main.unity scene
2. Set up Player, Enemy prefab, GameManager, etc.
3. Configure all components and references

**Quick Setup Checklist:**
- ✅ Create Main.unity scene
- ✅ Create Player (Sphere) with PlayerController and PlayerCollisionHandler
- ✅ Tag Player as "Player"
- ✅ Create Enemy prefab (Cube) with Enemy script
- ✅ Tag Enemy prefab as "Enemy"
- ✅ Create GameManager (empty GameObject) with GameManager script
- ✅ Create EnemySpawner (empty GameObject) with EnemySpawner script
- ✅ Create Particle System prefab
- ✅ Create UI Canvas with Text for score
- ✅ Link all references in Inspector

## Step 4: Run the Game

1. **Make sure Main.unity scene is open**
   - Check the Scene tab title shows "Main"
   - If not, double-click Main.unity in the Project window

2. **Press the Play Button** ▶️
   - Located at the top center of Unity Editor
   - Or press **Spacebar** (if configured) or **Ctrl+P** (Windows) / **Cmd+P** (Mac)

3. **Test the Game:**
   - Use **WASD** or **Arrow Keys** to move the Player (Sphere)
   - Enemies should spawn and chase you
   - When an Enemy hits you, game over triggers with particle effect

4. **Stop the Game:**
   - Press the Play button again to stop
   - Or press **Spacebar** / **Ctrl+P** / **Cmd+P**

## Troubleshooting

### "Scripts are not showing in Unity"
- Make sure scripts are in `Assets/Scripts/` folder
- Unity should auto-compile scripts. If not, try:
  - `Assets > Reimport All`
  - Check Console window for errors (Window > General > Console)

### "Scene not found"
- Create the scene: `File > New Scene > 3D`
- Save as: `Assets/Scenes/Main.unity`

### "Player/Enemy tags not found"
- Create tags: `Edit > Project Settings > Tags and Layers`
- Add "Player" and "Enemy" tags

### "Null Reference Errors"
- Make sure all Inspector references are assigned:
  - GameManager: ScoreText and ParticlePrefab
  - EnemySpawner: EnemyPrefab
  - Enemy: Target (can be left null, it auto-finds Player)

### "Player doesn't move"
- Make sure Player has Rigidbody component
- Check that PlayerController script is attached
- Make sure Rigidbody is NOT kinematic

### "Enemies don't spawn"
- Check EnemySpawner has EnemyPrefab assigned
- Verify EnemySpawner script is attached
- Check Console for errors

## Quick Test Mode

If you want to quickly test without full setup:
1. Create a simple scene with just:
   - Player (Sphere) with PlayerController
   - One Enemy cube in the scene (no spawner)
   - Basic ground plane
2. Press Play and test movement first
3. Then add the full setup later

---

**Need Help?** Check `SETUP_NOTES.md` for detailed component setup instructions.