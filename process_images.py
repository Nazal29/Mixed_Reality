from PIL import Image
import glob
import os

# List of targets
targets = ['apple_whole', 'apple_half', 'watermelon_whole', 'watermelon_half', 'orange_whole', 'orange_half', 'bomb_whole']
brain_dir = "C:/Users/ASUS/.gemini/antigravity/brain/ba9d7959-69ea-4d7c-a041-1637dd40b9b3"
output_dir = "C:/ZenBladeAR/Assets/Sprites"

os.makedirs(output_dir, exist_ok=True)

print("=== Memulai Pemrosesan Transparansi Gambar ===")
for target in targets:
    files = glob.glob(os.path.join(brain_dir, f"{target}_*.jpg"))
    if not files:
        print(f"File untuk {target} tidak ditemukan!")
        continue
    
    # Ambil file terbaru
    file_path = max(files, key=os.path.getctime)
    print(f"Memproses: {file_path}")
    
    img = Image.open(file_path).convert("RGBA")
    datas = img.getdata()
    
    newData = []
    for item in datas:
        # Jika piksel sangat dekat dengan putih, jadikan transparan
        # Gunakan toleransi threshold 235 agar pinggiran putih bersih hilang
        if item[0] > 235 and item[1] > 235 and item[2] > 235:
            newData.append((255, 255, 255, 0))
        else:
            newData.append(item)
            
    img.putdata(newData)
    output_path = os.path.join(output_dir, f"{target}.png")
    img.save(output_path, "PNG")
    print(f"Berhasil menyimpan: {output_path}")

print("=== Pemrosesan Gambar Selesai ===")
