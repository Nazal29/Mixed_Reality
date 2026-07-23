from pptx import Presentation
from pptx.util import Inches, Pt
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN
from pptx.enum.shapes import MSO_SHAPE

# ===== TEMA WARNA PREMIUM (Cyberpunk-Fire) =====
C_BG_DARK    = RGBColor(0x07, 0x07, 0x0F)   # Hitam kebiruan sangat gelap
C_BG_CARD    = RGBColor(0x11, 0x11, 0x22)   # Card gelap
C_BG_CARD2   = RGBColor(0x19, 0x19, 0x33)   # Card terang
C_BG_CODE    = RGBColor(0x08, 0x08, 0x15)   # Background blok kode
C_ACCENT_O   = RGBColor(0xFF, 0x6B, 0x00)   # Oranye menyala
C_ACCENT_Y   = RGBColor(0xFF, 0xB4, 0x00)   # Kuning emas
C_RED        = RGBColor(0xE0, 0x24, 0x24)   # Merah api
C_GREEN      = RGBColor(0x05, 0x96, 0x69)   # Hijau emerald
C_BLUE       = RGBColor(0x25, 0x63, 0xEB)   # Biru neon
C_PURPLE     = RGBColor(0x7C, 0x3A, 0xED)   # Ungu
C_WHITE      = RGBColor(0xFF, 0xFF, 0xFF)   # Putih murni
C_TEXT       = RGBColor(0xE2, 0xE8, 0xF0)   # Abu-abu sangat terang
C_TEXT_DIM   = RGBColor(0x94, 0xA3, 0xB8)   # Abu-abu sedang

prs = Presentation()
prs.slide_width  = Inches(13.33)
prs.slide_height = Inches(7.5)
BLANK = prs.slide_layouts[6]

# ===================================================
# UTILITY FUNCTIONS
# ===================================================

def set_bg(slide, color=C_BG_DARK):
    fill = slide.background.fill
    fill.solid()
    fill.fore_color.rgb = color

def draw_rect(slide, l, t, w, h, color):
    shape = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(l), Inches(t), Inches(w), Inches(h))
    shape.fill.solid()
    shape.fill.fore_color.rgb = color
    shape.line.fill.background()
    return shape

def draw_rounded_rect(slide, l, t, w, h, color):
    shape = slide.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(l), Inches(t), Inches(w), Inches(h))
    shape.fill.solid()
    shape.fill.fore_color.rgb = color
    shape.line.fill.background()
    return shape

def draw_circle(slide, l, t, size, color):
    shape = slide.shapes.add_shape(MSO_SHAPE.OVAL, Inches(l), Inches(t), Inches(size), Inches(size))
    shape.fill.solid()
    shape.fill.fore_color.rgb = color
    shape.line.fill.background()
    return shape

def draw_txt(slide, text, l, t, w, h, sz=14, bold=False, color=C_WHITE, align=PP_ALIGN.LEFT, italic=False, font="Calibri"):
    txBox = slide.shapes.add_textbox(Inches(l), Inches(t), Inches(w), Inches(h))
    tf = txBox.text_frame
    tf.word_wrap = True
    p = tf.paragraphs[0]
    p.alignment = align
    run = p.add_run()
    run.text = text
    run.font.size = Pt(sz)
    run.font.bold = bold
    run.font.italic = italic
    run.font.color.rgb = color
    run.font.name = font
    return txBox

def make_card(slide, l, t, w, h, border_color=C_ACCENT_O, bg_color=C_BG_CARD):
    draw_rounded_rect(slide, l, t, w, h, bg_color)
    draw_rect(slide, l, t + 0.05, 0.05, h - 0.1, border_color)

def make_header(slide, title, subtitle=None, slide_num=None):
    draw_rect(slide, 0, 0, 13.33, 1.2, C_BG_CARD)
    draw_rect(slide, 0, 1.15, 13.33, 0.05, C_ACCENT_O)
    
    if slide_num:
        draw_circle(slide, 0.3, 0.25, 0.7, C_ACCENT_O)
        draw_txt(slide, str(slide_num), 0.3, 0.28, 0.7, 0.65, sz=18, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)
        title_x = 1.2
    else:
        title_x = 0.5
        
    draw_txt(slide, title, title_x, 0.15, 11, 0.55, sz=24, bold=True, color=C_WHITE)
    if subtitle:
        draw_txt(slide, subtitle, title_x, 0.7, 11, 0.4, sz=12, color=C_ACCENT_Y, italic=True)

TOTAL_SLIDES = 10

def make_footer(slide, num, total=TOTAL_SLIDES):
    draw_rect(slide, 0, 7.2, 13.33, 0.3, C_BG_CARD)
    draw_txt(slide, "Metodologi MDLC — ZenBlade AR (Spatial Fruit Master)", 0.4, 7.22, 8, 0.25, sz=8, color=C_TEXT_DIM)
    draw_txt(slide, f"Slide {num} / {total}", 12.0, 7.22, 1.2, 0.25, sz=8, color=C_TEXT_DIM, align=PP_ALIGN.RIGHT)

# ===================================================
# SLIDE 1 — COVER / JUDUL UTAMA
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)

# Dekorasi Panel Samping Kiri
draw_rect(s, 0, 0, 0.4, 7.5, C_RED)
draw_rect(s, 0.4, 0, 0.08, 7.5, C_ACCENT_O)
draw_rect(s, 0.48, 0, 0.04, 7.5, C_ACCENT_Y)
draw_rect(s, 0.7, 0, 12.63, 7.5, C_BG_CARD)

# Judul Utama
draw_rect(s, 1.4, 0.8, 10.5, 0.05, C_ACCENT_O)
draw_txt(s, "🗡️  ZENBLADE AR", 1.4, 1.0, 11, 1.2, sz=52, bold=True, color=C_ACCENT_O)
draw_txt(s, "SPATIAL FRUIT MASTER", 1.4, 2.1, 11, 0.6, sz=26, bold=True, color=C_WHITE)
draw_txt(s, "Pengembangan Multimedia Interaktif Berdasarkan Siklus MDLC (Multimedia Development Life Cycle)", 1.4, 2.7, 11, 0.5, sz=13, color=C_TEXT_DIM, italic=True)
draw_rect(s, 1.4, 3.25, 10.5, 0.05, C_ACCENT_O)

# Deskripsi Proyek
desc = "Proyek implementasi game Augmented Reality berbasis sensor webcam laptop.\nMendeteksi gerakan 21 titik tangan secara real-time dan menerjemahkannya\nyang dipetakan menjadi gerakan sabetan pedang virtual (Virtual Blade) dengan integrasi Unity & Python."
draw_txt(s, desc, 1.4, 3.45, 10.5, 1.0, sz=11, color=C_TEXT)

# Anggota Kelompok & NIM
draw_txt(s, "KOLABORASI ANGGOTA KELOMPOK:", 1.4, 4.65, 10.5, 0.35, sz=12, bold=True, color=C_ACCENT_Y)
anggota = [
    ("Nazal Syamaidzar Mahendra",     "23.11.5547"),
    ("Muhammad Raihan Al Farizi",     "23.11.5548"),
    ("Dimas Bregas Khalis Sumarsana", "23.11.5539"),
    ("Wahid Nurrohim",                "23.11.5521"),
    ("Vendri Setyawan",               "23.11.5523"),
]
for i, (nama, nim) in enumerate(anggota):
    col = i % 3
    row = i // 3
    x = 1.4 + col * 3.55
    y = 5.05 + row * 0.55
    draw_rounded_rect(s, x, y, 3.35, 0.48, C_BG_CARD2)
    draw_txt(s, nama, x + 0.12, y + 0.04, 3.1, 0.22, sz=9.5, bold=True, color=C_WHITE)
    draw_txt(s, f"NIM: {nim}", x + 0.12, y + 0.26, 3.1, 0.2, sz=8.5, color=C_ACCENT_Y)

# Badge Metodologi
draw_rounded_rect(s, 1.4, 6.25, 10.5, 0.35, C_RED)
draw_txt(s, "METODOLOGI MULTIMEDIA: LUTHER-SUTOPO VERSION (6 TAHAPAN)", 1.4, 6.28, 10.5, 0.3, sz=9.5, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)

make_footer(s, 1)

# ===================================================
# SLIDE 2 — LATAR BELAKANG & METODOLOGI MDLC
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)
make_header(s, "Pendahuluan & Metodologi MDLC", "Permasalahan, Solusi, dan Struktur Multimedia Development Life Cycle", 2)

# Masalah & Solusi
make_card(s, 0.4, 1.4, 6.0, 2.5, C_RED)
draw_txt(s, "❌  Latar Belakang Permasalahan", 0.6, 1.45, 5.6, 0.35, sz=12, bold=True, color=C_RED)
m_text = "• Metode belajar pasif satu arah menurunkan minat belajar siswa secara drastis.\n• Game edukasi konvensional berbasis keyboard/mouse dirasa kurang interaktif.\n• Sensor webcam internal laptop jarang dimanfaatkan untuk aplikasi AR di sekolah.\n• Ketiadaan media instalasi praktis menghambat adopsi aplikasi AR berbasis AI."
draw_txt(s, m_text, 0.6, 1.85, 5.6, 1.9, sz=9.5, color=C_TEXT)

make_card(s, 0.4, 4.15, 6.0, 2.85, C_GREEN)
draw_txt(s, "✅  Solusi: ZenBlade AR", 0.6, 4.2, 5.6, 0.35, sz=12, bold=True, color=C_GREEN)
s_text = "• Game AR interaktif tebas buah secara hands-free (tangan kosong) depan webcam.\n• Menerapkan pustaka deep learning Google MediaPipe untuk melacak jari.\n• Tampilan Video real-time sebagai background dengan buah virtual 3D di depan.\n• Penyediaan informasi gizi (Bio-Slice) melayang sebagai media pembelajaran.\n• Pengemasan praktis ke dalam satu berkas installer Setup.exe siap pakai."
draw_txt(s, s_text, 0.6, 4.6, 5.6, 2.3, sz=9.5, color=C_TEXT)

# Overview MDLC
make_card(s, 6.8, 1.4, 6.1, 5.6, C_BLUE)
draw_txt(s, "📋  Penerapan Metodologi MDLC (Luther-Sutopo)", 7.0, 1.5, 5.7, 0.35, sz=13, bold=True, color=C_BLUE)
draw_rect(s, 7.0, 1.9, 5.7, 0.02, RGBColor(0x33,0x33,0x44))

mdlc_desc = [
    ("1. Concept (Pengonsepan)", "Menentukan parameter visi, genre, mekanika tebasan, info nutrisi gizi, target audiens, dan spesifikasi hardware PC/webcam."),
    ("2. Design (Perancangan)", "Merancang skema komunikasi data TCP socket port 5005, flowchart algoritma tracking, serta layout storyboard transisi antar scene."),
    ("3. Material Collecting", "Mengumpulkan grafis 2D sprites buah/bom, audio sound effects whoosh/ledakan/music, dan library coding OpenCV/MediaPipe."),
    ("4. Assembly (Pembuatan)", "Tahap pengkodean skrip Python AI bridge, script C# Unity, integrasi TCP socket local, peredaman getar, dan VFX partikel api dinamis."),
    ("5. Testing (Pengujian)", "Melakukan Black Box Testing fungsionalitas game serta evaluasi performa kuantitatif (stabilitas 60 FPS, latency tracking <45ms)."),
    ("6. Distribution (Distribusi)", "Membundel modul Python dan model AI .tflite via PyInstaller, serta membuat C# Custom Installer Setup.exe untuk deployment mudah."),
]
for i, (t, d) in enumerate(mdlc_desc):
    y = 2.0 + i * 0.83
    draw_txt(s, f"▸  {t}", 7.0, y, 5.7, 0.25, sz=10, bold=True, color=C_ACCENT_Y)
    draw_txt(s, d, 7.15, y + 0.25, 5.55, 0.55, sz=8.5, color=C_TEXT)

make_footer(s, 2)

# ===================================================
# SLIDE 3 — TAHAP 1: CONCEPT (PENGONSEPAN)
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)
make_header(s, "Tahap 1: Concept (Pengonsepan)", "Definisi Konseptual, Aturan Gameplay, dan Mekanika Interaktif", 3)

# Grid Kiri: Visi & Sasaran
make_card(s, 0.4, 1.4, 6.0, 5.6, C_RED)
draw_txt(s, "📌  Parameter Visi & Spesifikasi Teknis", 0.6, 1.5, 5.6, 0.4, sz=14, bold=True, color=C_RED)
draw_rect(s, 0.6, 1.9, 5.6, 0.02, C_RED)

params = [
    ("Tujuan Utama Aplikasi (Visi)", "Menghadirkan game AR inovatif yang tidak hanya menghibur, melainkan juga mendidik (edukasi gizi buah) serta mengajak pengguna aktif bergerak fisik di depan laptop untuk meningkatkan refleks motorik tangan-mata."),
    ("Target Pengguna & Platform", "Masyarakat umum dan pelajar sekolah dari segala umur. Berjalan pada platform Windows PC/Laptop dengan spesifikasi hardware kamera webcam terintegrasi standar."),
    ("Visual & Audio Aesthetics", "Kombinasi video asli dunia nyata (feed webcam) dengan visual buah-buahan virtual 2D yang memiliki animasi melayang (bobbing & spin). Efek sabetan menggunakan model pedang api oranye-merah yang futuristik."),
]
for i, (label, val) in enumerate(params):
    y = 2.05 + i * 1.62
    draw_txt(s, f"▸  {label}", 0.6, y, 5.6, 0.3, sz=11, bold=True, color=C_ACCENT_Y)
    draw_txt(s, val, 0.75, y + 0.3, 5.4, 1.2, sz=9.5, color=C_TEXT)

# Grid Kanan: Mekanika Game
make_card(s, 6.8, 1.4, 6.1, 5.6, C_ACCENT_O)
draw_txt(s, "💡  Aturan Gameplay & Mekanika Interaktif", 7.0, 1.5, 5.7, 0.4, sz=14, bold=True, color=C_ACCENT_O)
draw_rect(s, 7.0, 1.9, 5.7, 0.02, C_ACCENT_O)

fitur = [
    ("Hands-Free Spasial", "Pemain meletakkan tangan di depan webcam. Jari telunjuk bertindak sebagai pedang virtual tanpa menyentuh tombol mouse atau keyboard komputer."),
    ("Hologram Nutrisi (Bio-Slice)", "Setiap kali buah terbelah, pop-up UI melayang muncul sesaat menampilkan kandungan vitamin & nutrisi buah tersebut (cth: 'Vitamin C +15! Imunitas!')."),
    ("Slice Physics & Juice Particle", "Tebasan yang memotong collider buah memicu spawning dua pecahan belahan buah yang jatuh secara dinamis beserta cipratan jus partikel berwarna buah."),
    ("Bom & Getaran Layar", "Bom muncul acak untuk memberi tantangan. Jika tersentuh pedang, ledakan dahsyat di-trigger, layar bergetar hebat (Camera Shake), memicu game over."),
]
for i, (title, desc) in enumerate(fitur):
    y = 2.05 + i * 1.25
    draw_txt(s, f"✦  {title}", 7.0, y, 5.7, 0.3, sz=11, bold=True, color=C_ACCENT_Y)
    draw_txt(s, desc, 7.15, y + 0.3, 5.5, 0.9, sz=9.5, color=C_TEXT)

make_footer(s, 3)

# ===================================================
# SLIDE 4 — TAHAP 2: DESIGN (ARSITEKTUR & FLOWCHART)
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)
make_header(s, "Tahap 2: Design (Perancangan Sistem & Storyboard)", "Rancangan Arsitektur TCP Socket, Flowchart Logika, dan Storyboard Layar", 4)

# Arsitektur & Alur Data
make_card(s, 0.4, 1.4, 6.0, 5.6, C_ACCENT_O)
draw_txt(s, "📡  Arsitektur Sistem & Komunikasi TCP/IP", 0.6, 1.5, 5.6, 0.4, sz=14, bold=True, color=C_ACCENT_O)
draw_rect(s, 0.6, 1.9, 5.6, 0.02, C_ACCENT_O)

arcs = [
    ("Lokal IP & Port 5005", "Python AI bertindak sebagai Server TCP lokal (127.0.0.1) untuk menjamin latency sangat minimal (<5ms) dan performa transfer real-time."),
    ("Format Paket Biner", "Data dikirim per-frame berupa byte array terpadu: Header 4-byte (panjang data) -> Byte frame gambar JPEG -> Koordinat 21 landmark JSON string."),
    ("Asynchronous Multi-Threading", "Penerimaan socket di Unity diproses pada thread latar belakang (Background Thread) agar tidak mengganggu kecepatan frame render utama game."),
    ("Thread Synchronization Lock", "Keyword lock(frameLock) di C# mengunci variabel frame biner sebelum dibaca thread utama guna meminimalkan getaran koordinat (race condition)."),
]
for i, (title, desc) in enumerate(arcs):
    y = 2.02 + i * 1.22
    draw_txt(s, f"▫  {title}", 0.6, y, 5.6, 0.3, sz=11, bold=True, color=C_ACCENT_Y)
    draw_txt(s, desc, 0.75, y + 0.3, 5.4, 0.9, sz=9.5, color=C_TEXT)

# Flowchart & Storyboard
make_card(s, 6.8, 1.4, 6.1, 5.6, C_BLUE)
draw_txt(s, "📊  Logika Flowchart & Konsep Storyboard Scene", 7.0, 1.5, 5.7, 0.4, sz=14, bold=True, color=C_BLUE)
draw_rect(s, 7.0, 1.9, 5.7, 0.02, C_BLUE)

fc_sb = [
    ("Alur Utama Program (Flowchart)", "1. Launcher memulai server Python AI -> 2. Game Unity menyala & koneksi TCP terjalin -> 3. Loop deteksi landmark tangan -> 4. Konversi koordinat & smoothdamp -> 5. Tumbukan blade buah/bom -> 6. Update UI skor / trigger gameover."),
    ("Storyboard: Menu Utama (MainMenu)", "Layar awal menampilkan judul 'ZENBLADE AR' di atas, skor tertinggi (Highscore), dan instruksi permainan. Background berupa feed video kamera. Tombol bermain berupa buah semangka berputar 'START'."),
    ("Storyboard: Sesi Gameplay & Game Over", "Buah melambung, jari mendeteksi sabetan menyala gradasi api. Teks gizi melayang di atas belahan buah. Jika sabetan menyentuh bom: ledakan besar ter-trigger, memicu getaran kamera dan tampilan skor akhir Game Over."),
]
for i, (title, desc) in enumerate(fc_sb):
    y = 2.02 + i * 1.62
    draw_txt(s, f"✦  {title}", 7.0, y, 5.7, 0.35, sz=11, bold=True, color=C_ACCENT_Y)
    draw_txt(s, desc, 7.15, y + 0.35, 5.5, 1.2, sz=9.5, color=C_TEXT)

make_footer(s, 4)

# ===================================================
# SLIDE 5 — TAHAP 3: MATERIAL COLLECTING
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)
make_header(s, "Tahap 3: Material Collecting (Pengumpulan Bahan)", "Penyediaan Aset Grafis, Audio, dan Library Pemrograman", 5)

# 3 Kategori Material
kategori = [
    ("🖼️", "Aset Visual & Grafis",
     [
         "Sprite Buah Semangka (Watermelon) utuh dan versi belahan",
         "Sprite Buah Apel (Apple) utuh dan versi belahan",
         "Sprite Buah Jeruk (Orange) utuh dan versi belahan",
         "Sprite Bom (Bomb) model klasik dengan sumbu menyala",
         "Teks font custom bergaya digital futuristik untuk UI",
         "Material shader Additive untuk efek pedang menyala",
     ], C_RED),
    ("🔊", "Aset Audio (Sound FX)",
     [
         "whooshSound.wav - Diputar saat sabetan tangan bergerak cepat",
         "splatSound.wav - Diputar ketika buah terbelah sukses",
         "explosionSound.wav - Suara ledakan dahsyat saat mengenai bom",
         "comboAnnounce.wav - Suara efek saat kelipatan combo tercapai",
         "backgroundMusic.mp3 - Musik pengiring gameplay yang energik",
     ], C_GREEN),
    ("📦", "Library, Framework & Tools",
     [
         "Google MediaPipe (Python) - Untuk pendeteksian landmark tangan",
         "OpenCV (cv2) - Menangani input webcam, pengkodean gambar",
         "Unity UI Package - Menyediakan infrastruktur canvas, teks, dll",
         "PyInstaller - Untuk membundel script Python menjadi executable",
         "C# Compiler (csc.exe) - Mengompilasi script pembangun installer",
     ], C_BLUE),
]

for i, (icon, judul, items, color) in enumerate(kategori):
    x = 0.4 + i * 4.25
    make_card(s, x, 1.4, 4.05, 5.6, color, C_BG_CARD)
    # Circle icon
    draw_circle(s, x + 1.6, 1.55, 0.7, color)
    draw_txt(s, icon, x + 1.6, 1.58, 0.7, 0.65, sz=24, align=PP_ALIGN.CENTER)
    # Judul
    draw_txt(s, judul, x + 0.15, 2.35, 3.75, 0.4, sz=14, bold=True, color=color, align=PP_ALIGN.CENTER)
    draw_rect(s, x + 0.4, 2.75, 3.25, 0.02, color)
    # List item
    for j, item in enumerate(items):
        draw_txt(s, f"▫  {item}", x + 0.15, 2.9 + j * 0.65, 3.75, 0.6, sz=9.5, color=C_TEXT)

make_footer(s, 5)

# ===================================================
# SLIDE 6 — TAHAP 4: ASSEMBLY (PYTHON CODE DETEKSI JARI & SOCKET)
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)
make_header(s, "Tahap 4: Assembly — Pemrograman Python AI Bridge", "Implementasi Deteksi Tangan MediaPipe, OpenCV, dan Transmisi TCP Socket", 6)

# Blok Kode
make_card(s, 0.4, 1.4, 6.0, 5.6, C_GREEN)
draw_txt(s, "📄  ar_bridge.py — Deteksi AI & Serialization", 0.65, 1.5, 5.5, 0.4, sz=13, bold=True, color=C_GREEN)
draw_rect(s, 0.65, 1.9, 5.5, 0.02, RGBColor(0x33,0x33,0x44))

code_py = """# Inisialisasi MediaPipe Hands
mp_hands = mp.solutions.hands
hands = mp_hands.Hands(max_num_hands=1, 
    min_detection_confidence=0.7)

# Loop video frame capture & processing
ret, frame = cap.read()
frame = cv2.flip(frame, 1) # Mirroring horizontal
rgb_frame = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)
results = hands.process(rgb_frame)

# Ambil koordinat landmark & serialization
landmark_data = []
if results.multi_hand_landmarks:
    for lm in results.multi_hand_landmarks[0].landmark:
        landmark_data.append({'x': lm.x, 'y': lm.y, 'z': lm.z})
json_bytes = json.dumps(landmark_data).encode('utf-8')

# Kompresi & pengiriman biner via TCP Socket
_, jpeg_bytes = cv2.imencode('.jpg', frame, 
                [cv2.IMWRITE_JPEG_QUALITY, 80])
payload_len = len(jpeg_bytes) + len(json_bytes)
conn.sendall(payload_len.to_bytes(4, 'big'))
conn.sendall(jpeg_bytes)
conn.sendall(json_bytes)"""

draw_rounded_rect(s, 0.65, 1.98, 5.5, 4.8, C_BG_CODE)
draw_txt(s, code_py, 0.75, 2.02, 5.3, 4.7, sz=8.2, color=C_GREEN, font="Consolas")

# Penjelasan Detail
make_card(s, 6.8, 1.4, 6.1, 5.6, C_ACCENT_O)
draw_txt(s, "💡  Analisis Teknis & Fungsi Deteksi Jari", 7.05, 1.5, 5.6, 0.4, sz=14, bold=True, color=C_ACCENT_O)
draw_rect(s, 7.05, 1.9, 5.6, 0.02, RGBColor(0x33,0x33,0x44))

penj_py = [
    ("Webcam & Mirroring (cv2.flip)", "Membuka akses webcam laptop bawaan secara looping. Mirroring horizontal (`cv2.flip(frame, 1)`) wajib dilakukan agar gerakan tangan kiri fisik pemain tampil selaras di sebelah kiri layar Unity."),
    ("Deteksi Landmark AI MediaPipe", "Fungsi `hands.process` mengeksekusi model TFLite AI MediaPipe untuk memetakan koordinat tangan. Kita menargetkan landmark nomor 8 (ujung jari telunjuk) untuk menggerakkan pedang."),
    ("Kompresi Citra JPEG Dinamis", "Frame mentah webcam bertipe NumPy Array dikompresi ke JPEG dengan kualitas 80%. Ukuran frame menyusut ~10x lipat (dari ~900KB menjadi ~50KB) untuk menghemat bandwidth pengiriman data."),
    ("Protokol Transmisi Biner TCP", "Koordinat diserialkan ke JSON UTF-8. Seluruh byte (JPEG + JSON) dikirim lewat `socket.sendall` didahului header integer 4-byte big-endian untuk menetapkan total panjang payload."),
]
for i, (title, desc) in enumerate(penj_py):
    y = 2.05 + i * 1.25
    draw_txt(s, f"▸  {title}", 7.05, y, 5.6, 0.3, sz=11, bold=True, color=C_ACCENT_Y)
    draw_txt(s, desc, 7.2, y + 0.3, 5.45, 0.9, sz=9.5, color=C_TEXT)

make_footer(s, 6)

# ===================================================
# SLIDE 7 — TAHAP 4: ASSEMBLY (UNITY CLIENT SOCKET & SMOOTHING)
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)
make_header(s, "Tahap 4: Assembly — Pemrograman Unity Client", "Skrip Penerimaan Background Socket, Mapping Jari, dan Smoothing Jitter", 7)

# Blok Kode
make_card(s, 0.4, 1.4, 6.0, 5.6, C_BLUE)
draw_txt(s, "📄  ARBridgeClient.cs — Socket & Smoothing", 0.65, 1.5, 5.5, 0.4, sz=13, bold=True, color=C_BLUE)
draw_rect(s, 0.65, 1.9, 5.5, 0.02, RGBColor(0x33,0x33,0x44))

code_cs = """// Terima biner & decode JPEG ke Texture
if (newFrameAvailable) {
    byte[] imageBytes;
    lock (frameLock) { // Lock mutex thread
        imageBytes = latestJpegBytes;
        newFrameAvailable = false;
    }
    webcamTexture.LoadImage(imageBytes); // Decode
    webcamRenderer.material.mainTexture = webcamTexture;
}

// Konversi koordinat normalized ke pixel kamera
float unityX = indexTip.x;
float unityY = 1.0f - indexTip.y; // Balik sumbu Y
Vector3 screenPos = new Vector3(unityX * Screen.width, 
                     unityY * Screen.height, 10f);
Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

// SmoothDamp getaran jitter tangan
float dist = Vector3.Distance(smoothedPosition, worldPos);
if (dist > deadZone) {
    smoothedPosition = Vector3.SmoothDamp(
        smoothedPosition, worldPos, ref smoothVelocity,
        smoothTime); // smoothTime = 0.06 detik
    bladeController.position = smoothedPosition;
}"""

draw_rounded_rect(s, 0.65, 1.98, 5.5, 4.8, C_BG_CODE)
draw_txt(s, code_cs, 0.75, 2.02, 5.3, 4.7, sz=8.2, color=C_BLUE, font="Consolas")

# Penjelasan Detail
make_card(s, 6.8, 1.4, 6.1, 5.6, C_ACCENT_O)
draw_txt(s, "💡  Analisis Teknis & Pemetaan Koordinat", 7.05, 1.5, 5.6, 0.4, sz=14, bold=True, color=C_ACCENT_O)
draw_rect(s, 7.05, 1.9, 5.6, 0.02, RGBColor(0x33,0x33,0x44))

penj_cs = [
    ("Asynchronous Multi-Thread Receiver", "Proses socket berjalan di thread latar belakang (background thread) agar tidak mengganggu rendering game. Mutex `lock (frameLock)` digunakan untuk menukar data secara aman ke main thread."),
    ("Dekompresi Texture2D Dinamis", "Fungsi `LoadImage` dari Unity mendecompress byte biner JPEG secara runtime ke kartu grafis (GPU). Tekstur dipetakan ke material Unlit pada objek Quad world-space di posisi Z=9."),
    ("Pemetaan & Pembalikan Sumbu Y", "MediaPipe menggunakan Y=0 di pojok kiri atas, sedangkan Unity Y=0 di pojok kiri bawah. Operasi `1.0f - indexTip.y` membalikkan sumbu Y. Koordinat dipetakan ke dunia 3D via `ScreenToWorldPoint`."),
    ("Filter Jitter (SmoothDamp & Deadzone)", "Untuk meredam getaran koordinat akibat noise webcam, game memfilter gerakan mikro di bawah `deadZone` (0.015 unit) dan menerapkan interpolasi pegas `SmoothDamp` (smoothTime = 0.06s)."),
]
for i, (title, desc) in enumerate(penj_cs):
    y = 2.05 + i * 1.25
    draw_txt(s, f"▸  {title}", 7.05, y, 5.6, 0.3, sz=11, bold=True, color=C_ACCENT_Y)
    draw_txt(s, desc, 7.2, y + 0.3, 5.45, 0.9, sz=9.5, color=C_TEXT)

make_footer(s, 7)

# ===================================================
# SLIDE 8 — TAHAP 4: ASSEMBLY (UNITY GAME PLAY & VFX CODE)
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)
make_header(s, "Tahap 4: Assembly — Pemrograman Game Logic & Efek Visual", "Skrip Deteksi Tebasan Buah, Multiplier Combo, dan VFX Partikel Api", 8)

# Blok Kode
make_card(s, 0.4, 1.4, 6.0, 5.6, C_BLUE)
draw_txt(s, "📄  Fruit.cs & Blade.cs — Logic & Particle", 0.65, 1.5, 5.5, 0.4, sz=13, bold=True, color=C_BLUE)
draw_rect(s, 0.65, 1.9, 5.5, 0.02, RGBColor(0x33,0x33,0x44))

code_game = """// OnTriggerEnter2D - Dipanggil saat pedang menyentuh buah
void OnTriggerEnter2D(Collider2D other) {
    if (other.CompareTag("Blade") && !isSliced) {
        isSliced = true; // Debounce double-slice
        
        // Spawn 2 belahan buah terpisah
        Quaternion rot = Quaternion.Euler(0, 0, Random.Range(-30f,30f));
        Instantiate(slicedHalfPrefab, transform.position, rot);
        
        // Spawn partikel cipratan jus (juice splash)
        Instantiate(juiceParticlePrefab, transform.position, Quaternion.identity);
        
        // Tambah skor & pop-up gizi Bio-Slice
        GameManager.Instance.OnFruitSliced(scoreValue, transform.position);
        Destroy(gameObject); // Hancurkan buah utuh
    }
}

// Trigger partikel percikan sabetan cepat di Blade.cs
if (slashSplash != null && velocity > 1.5f && slashCooldown <= 0f) {
    Vector3 moveDir = (currentPos - prevPos).normalized;
    slashSplash.transform.rotation = Quaternion.LookRotation(moveDir, Vector3.forward);
    slashSplash.Play(); // Trigger burst
    slashCooldown = 0.06f; // Cooldown 60ms
}"""

draw_rounded_rect(s, 0.65, 1.98, 5.5, 4.8, C_BG_CODE)
draw_txt(s, code_game, 0.75, 2.02, 5.3, 4.7, sz=8.0, color=C_BLUE, font="Consolas")

# Penjelasan Detail
make_card(s, 6.8, 1.4, 6.1, 5.6, C_ACCENT_O)
draw_txt(s, "💡  Detail Logika Tumbukan & VFX", 7.05, 1.5, 5.6, 0.4, sz=14, bold=True, color=C_ACCENT_O)
draw_rect(s, 7.05, 1.9, 5.6, 0.02, RGBColor(0x33,0x33,0x44))

penj_game = [
    ("Trigger Tumbukan & Debounce Flag", "Unity Physics 2D mendeteksi sentuhan blade melalui `OnTriggerEnter2D`. Bendera `isSliced` diset `true` saat tumbukan pertama untuk memproteksi penambahan skor berulang (double-slice)."),
    ("Spawning Belahan Buah & Partikel Jus", "Metode `Instantiate` menggandakan prefab belahan buah yang terpasang RigidBody2D agar jatuh secara dinamis. Diiringi emisi partikel warna jus sesuai buah."),
    ("Pop-up Gizi Bio-Slice & Sound FX", "Fungsi `OnFruitSliced` mengirim koordinat tebasan ke GameManager untuk menampilkan teks gizi melayang secara 3D, diiringi sound effect cipratan buah terpotong."),
    ("Semburan Partikel Slash Splash", "Jika tangan berayun kencang (>1.5 unit/s), partikel menyembur dengan rotasi dinamis searah gerakan sabetan. Cooldown 60ms disiapkan agar partikel tidak menumpuk."),
]
for i, (title, desc) in enumerate(penj_game):
    y = 2.05 + i * 1.25
    draw_txt(s, f"▸  {title}", 7.05, y, 5.6, 0.3, sz=11, bold=True, color=C_ACCENT_Y)
    draw_txt(s, desc, 7.2, y + 0.3, 5.45, 0.9, sz=9.5, color=C_TEXT)

make_footer(s, 8)

# ===================================================
# SLIDE 9 — TAHAP 5: TESTING (PENGUJIAN & EVALUASI PERFORMA)
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)
make_header(s, "Tahap 5: Testing — Hasil Evaluasi Fungsional & Kinerja", "Hasil Uji Black Box Fungsionalitas dan Metrik Performa Game", 9)

# Tabel Pengujian Black Box (Kiri)
make_card(s, 0.4, 1.4, 6.0, 5.6, C_BLUE)
draw_txt(s, "📋  Black Box Testing (Fungsional)", 0.65, 1.5, 5.5, 0.4, sz=13, bold=True, color=C_BLUE)
draw_rect(s, 0.65, 1.9, 5.5, 0.02, RGBColor(0x33,0x33,0x44))

# Kolom tabel
cols_t = [("Kasus Uji", 2.0), ("Hasil Diharapkan", 2.2), ("Hasil", 1.0)]
hx = 0.65
for title, w in cols_t:
    draw_rounded_rect(s, hx, 2.0, w, 0.3, C_BLUE)
    draw_txt(s, title, hx, 2.02, w, 0.28, sz=8.5, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)
    hx += w + 0.08

data_t = [
    ("Koneksi Socket TCP", "Python & Unity terhubung", "Sesuai (OK)"),
    ("Pelacakan Tangan", "Blade mengikuti jari", "Sesuai (OK)"),
    ("Tebasan Buah", "Buah belah, skor bertambah", "Sesuai (OK)"),
    ("Hologram Bio-Slice", "Info gizi melayang muncul", "Sesuai (OK)"),
    ("Tabrakan Bom", "Ledakan & game over aktif", "Sesuai (OK)"),
    ("Combo Multiplier", "Skor combo berlipat ganda", "Sesuai (OK)"),
    ("Penyimpanan Skor", "Highscore terupdate", "Sesuai (OK)"),
]
for ri, row in enumerate(data_t):
    ry = 2.38 + ri * 0.58
    bg_r = C_BG_CARD2 if ri % 2 == 0 else C_BG_CARD
    hx = 0.65
    for ci, (val, w) in enumerate(cols_t):
        draw_rounded_rect(s, hx, ry, w, 0.52, bg_r)
        c_val = C_GREEN if "Sesuai" in row[ci] else C_TEXT
        draw_txt(s, row[ci], hx + 0.05, ry + 0.08, w - 0.1, 0.4, sz=8, color=c_val, align=PP_ALIGN.CENTER)
        hx += w + 0.08

# Metrik Performa (Kanan)
make_card(s, 6.8, 1.4, 6.1, 5.6, C_GREEN)
draw_txt(s, "⚡  Analisis Kinerja & Kelancaran", 7.05, 1.5, 5.6, 0.4, sz=13, bold=True, color=C_GREEN)
draw_rect(s, 7.05, 1.9, 5.6, 0.02, RGBColor(0x33,0x33,0x44))

perfs = [
    ("Frame Rate Game (Unity Client)", "60 FPS Konstan", "Game physics, partikel api, dan background video berjalan sangat mulus tanpa drop frame di laptop i5 RAM 8GB."),
    ("Frame Rate AI (Python Server)", "30 FPS Stabil", "Thread OpenCV capture & pemrosesan MediaPipe berjalan efisien di background thread tanpa membebani GPU."),
    ("Latency End-To-End", "<45 milidetik", "Respon dari gerakan tangan fisik hingga sabetan pedang di layar tidak terasa delay, memberikan refleks bermain instan."),
    ("Deadzone & SmoothDamp Filter", "Optimasi Jitter", "Jitter getaran noise piksel kamera hilang total. Blade meluncur halus, dan aman menghilang saat tangan keluar frame."),
]
for i, (title, val, desc) in enumerate(perfs):
    y = 2.02 + i * 1.25
    draw_txt(s, f"▸  {title} :  {val}", 7.05, y, 5.6, 0.3, sz=10.5, bold=True, color=C_ACCENT_Y)
    draw_txt(s, desc, 7.2, y + 0.3, 5.45, 0.9, sz=9.5, color=C_TEXT)

make_footer(s, 9)

# ===================================================
# SLIDE 10 — TAHAP 6: DISTRIBUTION, TANTANGAN, KESIMPULAN
# ===================================================
s = prs.slides.add_slide(BLANK)
set_bg(s)
make_header(s, "Tahap 6: Distribution, Tantangan & Kesimpulan", "Fase Pengemasan, Hambatan Teknis, dan Evaluasi Akhir Proyek MDLC", 10)

# Distribusi & Deployment
make_card(s, 0.4, 1.4, 4.0, 5.6, C_PURPLE)
draw_txt(s, "📦  Tahap 6: Distribution", 0.65, 1.5, 3.5, 0.4, sz=13, bold=True, color=C_PURPLE)
draw_rect(s, 0.65, 1.9, 3.5, 0.02, RGBColor(0x33,0x33,0x44))
dist_text = (
    "•  **Bundling Python:** Folder ar_bridge dipaketkan menggunakan PyInstaller beserta model TFLite MediaPipe.\n\n"
    "•  **Build Executable:** Unity di-build menghasilkan berkas utama ZenBladeAR.exe.\n\n"
    "•  **Penyatuan Folder Release:** Output dikelompokkan ke dalam folder distribusi 'Release'.\n\n"
    "•  **C# Custom Installer:** Dikompilasi menggunakan csc.exe menjadi satu file Setup.exe mandiri (~450MB) yang otomatis memasang game & membuat shortcut desktop."
)
draw_txt(s, dist_text, 0.65, 2.05, 3.5, 4.8, sz=9.5, color=C_TEXT)

# Tantangan & Solusi
make_card(s, 4.6, 1.4, 4.1, 5.6, C_RED)
draw_txt(s, "⚠️  Tantangan & Solusi Teknis", 4.85, 1.5, 3.6, 0.4, sz=13, bold=True, color=C_RED)
draw_rect(s, 4.85, 1.9, 3.6, 0.02, RGBColor(0x33,0x33,0x44))
t_text = (
    "1. **MediaPipe Model Crash:** Model AI .tflite tidak terbawa otomatis. *Solusi:* Edit berkas .spec PyInstaller untuk menyalin models secara paksa.\n\n"
    "2. **Kamera Menutupi Buah:** Canvas UI Overlay selalu render di atas 3D. *Solusi:* Ganti ke world-space 3D Quad di Z=9 (belakang game).\n\n"
    "3. **Shortcut Admin Path Salah:** Program crash karena System32. *Solusi:* Tambah perintah proteksi cd /d \"%~dp0\" di baris pertama launcher .bat."
)
draw_txt(s, t_text, 4.85, 2.05, 3.6, 4.8, sz=9.5, color=C_TEXT)

# Kesimpulan & Saran
make_card(s, 8.9, 1.4, 4.0, 5.6, C_GREEN)
draw_txt(s, "✅  Kesimpulan & Saran Proyek", 9.15, 1.5, 3.5, 0.4, sz=13, bold=True, color=C_GREEN)
draw_rect(s, 9.15, 1.9, 3.5, 0.02, RGBColor(0x33,0x33,0x44))
k_text = (
    "•  **MDLC Sukses:** Siklus Luther-Sutopo MDLC dari Concept hingga Distribution sukses diselesaikan.\n\n"
    "•  **Integrasi Hand Tracking:** MediaPipe & Unity terintegrasi dengan latency sangat rendah (<45ms).\n\n"
    "•  **Deployment Mandiri:** Installer Setup.exe terbukti berjalan lancar di komputer target lain.\n\n"
    "•  **Saran Lanjutan:**\n"
    "  - Tambah mode Multiplayer lokal.\n"
    "  - Porting ke Mobile (Android/iOS).\n"
    "  - Tambah mode kuis edukatif gizi."
)
draw_txt(s, k_text, 9.15, 2.05, 3.5, 4.8, sz=9.5, color=C_TEXT)

make_footer(s, 10)

# ===================================================
# SAVE FILE
# ===================================================
output_path = r"C:\ZenBladeAR\ZenBlade_AR_Presentasi_MDLC_10Slides.pptx"
prs.save(output_path)
print(f"PPT MDLC Sukses Dibuat: {output_path}")

