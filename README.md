# Technical Artist Automation Tools (Python)

This repository contains a collection of Python-based automation tools designed to assist Technical Artists in real-world game production pipelines. These tools focus on asset organization, optimization, and production efficiency for engines such as Unity and Unreal.

---

## 1. Game Asset Batch Renamer

**File:** asset_renamer.py

Renames all assets inside a folder using a specified prefix and auto-incrementing index.

### Use Case

- Enforces naming conventions for Unity projects

- Prevents duplicate asset names

- Simplifies large asset imports

### Features

- Supports all file formats

- Automatic numbering

- Preserves original file extensions

---

## 2. Texture Size Optimizer

**File:** texture_optimizer.py

Checks and warns if textures exceed ideal game-ready resolutions (512, 1024, 2048).

### Use Case

- Prevents oversized mobile textures

- Improves runtime performance

- Helps artists follow optimization guidelines

---

## 3. Production Folder Organizer

**File:** folder_organizer.py

Automatically sorts assets into folders based on file type.

### Use Case

- Keeps Unity project clean

- Reduces manual file sorting

- Improves team workflow efficiency

---

## 4. Image Resolution Checker

**File:** resolution_checker.py

Scans image assets and logs resolutions for optimization review.

### Use Case

- Detects unnecessarily high-resolution textures

- Supports asset audit before engine import

---

## 5. Batch Image Format Converter

**File:** batch_image_converter.py

Converts multiple images into a target format (PNG/JPG).

### Use Case

- Standardizes texture formats for engines

- Reduces inconsistent asset formats

- Improves pipeline compatibility

---

## 6. Unity Game Project

**Folder:** unity-game/

A complete Unity 3D game project demonstrating Technical Artist skills in game development and scripting.

### Game Features

- Player controller with WASD movement
- Enemy AI with chase behavior
- Dynamic enemy spawning system
- Collision detection and game over mechanics
- Particle effects system
- UI score tracking

### Technologies

- Unity 2022.3.0f1
- C# scripting
- Physics-based gameplay (Rigidbody)
- Particle Systems
- Unity UI System

### Project Structure

```
unity-game/
├── Assets/
│   └── Scripts/
│       ├── PlayerController.cs
│       ├── Enemy.cs
│       ├── EnemySpawner.cs
│       ├── GameManager.cs
│       └── PlayerCollisionHandler.cs
├── ProjectSettings/
└── Packages/
```

### Getting Started

1. Open the `unity-game` folder in Unity Hub
2. Follow the setup instructions in `QUICK_START.md` or `HOW_TO_RUN_THE_GAME.md`
3. Create a scene and set up GameObjects as documented
4. Press Play to test the game

### Documentation

- `QUICK_START.md` - Quick setup guide
- `HOW_TO_RUN_THE_GAME.md` - Detailed gameplay instructions
- `COMMON_UNITY_MESSAGES.md` - Troubleshooting guide

---

## Tools & Technologies

- Python 3.x
- OS Module
- Pillow (for image processing)
- Unity 2022.3.0f1
- C# (.NET Framework)
- Designed for Game Production Pipelines

---

## Author

**<Your Name>**  

Aspiring Technical Artist Intern  

Python | C# | Game Pipelines | Automation | AI-assisted Development
