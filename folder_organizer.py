import os
import shutil

source_folder = input("Enter folder path: ")

file_types = {
    "Images": [".png", ".jpg", ".jpeg"],
    "Models": [".fbx", ".obj"],
    "Scripts": [".py", ".cs"],
    "Documents": [".pdf", ".txt"]
}

for folder in file_types:
    os.makedirs(os.path.join(source_folder, folder), exist_ok=True)

for file in os.listdir(source_folder):
    file_path = os.path.join(source_folder, file)
    if os.path.isfile(file_path):
        ext = os.path.splitext(file)[1].lower()
        for folder, extensions in file_types.items():
            if ext in extensions:
                shutil.move(file_path, os.path.join(source_folder, folder, file))
                break

print("Assets organized successfully.")
