from PIL import Image
import os

folder = input("Enter texture folder path: ")

for file in os.listdir(folder):
    if file.endswith((".png", ".jpg", ".jpeg")):
        img = Image.open(os.path.join(folder, file))
        width, height = img.size
        print(f"{file} -> {width} x {height}")
