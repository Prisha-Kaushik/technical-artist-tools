from PIL import Image
import os

folder = input("Enter image folder path: ")
target_format = input("Enter target format (png/jpg): ").lower()

for file in os.listdir(folder):
    if file.endswith((".png", ".jpg", ".jpeg")):
        img = Image.open(os.path.join(folder, file))
        filename = os.path.splitext(file)[0]
        img.save(os.path.join(folder, f"{filename}.{target_format}"))

print("Batch conversion completed.")
