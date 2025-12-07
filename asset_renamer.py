import os

folder = input("Enter folder path: ")
prefix = input("Enter prefix for file names: ")

files = [f for f in os.listdir(folder) if os.path.isfile(os.path.join(folder, f))]

for index, file in enumerate(files, start=1):
    file_path = os.path.join(folder, file)
    ext = os.path.splitext(file)[1]
    new_name = f"{prefix}_{index:03d}{ext}"
    new_path = os.path.join(folder, new_name)
    os.rename(file_path, new_path)
    print(f"Renamed: {file} -> {new_name}")

print("Batch renaming completed.")
