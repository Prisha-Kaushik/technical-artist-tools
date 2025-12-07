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

## Tools & Technologies

- Python 3.x

- OS Module

- Pillow (for image processing)

- Designed for Game Production Pipelines

---

## Author

**<Your Name>**  

Aspiring Technical Artist Intern  

Python | C# | Game Pipelines | Automation | AI-assisted Development
