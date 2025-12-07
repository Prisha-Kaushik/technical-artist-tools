from PIL import Image
import os

folder = input("Enter texture folder path: ")
max_size = 2048

for file in os.listdir(folder):
    if file.endswith((".png", ".jpg", ".jpeg")):
        path = os.path.join(folder, file)
        img = Image.open(path)
        w, h = img.size
        if w > max_size or h > max_size:
            img.thumbnail((max_size, max_size))
            img.save(path)
            print(f"Optimized: {file}")
        else:
            print(f"Already optimized: {file}")
