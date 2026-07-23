from pptx import Presentation
from pptx.util import Inches, Pt, Emu
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.enum.shapes import MSO_SHAPE
import os

# ===== PALET WARNA PREMIUM =====
C_BG_DARK    = RGBColor(0x0A, 0x0A, 0x14)   # Latar utama (hampir hitam kebiruan)
C_BG_CARD    = RGBColor(0x14, 0x14, 0x28)   # Card/kotak konten
C_BG_CARD2   = RGBColor(0x1A, 0x1A, 0x32)   # Card lebih terang
C_BG_CODE    = RGBColor(0x0D, 0x0D, 0x1A)   # Blok kode
C_ACCENT1    = RGBColor(0xFF, 0x6B, 0x35)   # Oranye utama (aksen primer)
C_ACCENT2    = RGBColor(0xFF, 0x9F, 0x1C)   # Kuning-oranye (aksen sekunder)
C_RED        = RGBColor(0xE8, 0x2C, 0x3C)   # Merah cerah
C_GREEN      = RGBColor(0x00, 0xD2, 0x7A)   # Hijau cerah
C_BLUE       = RGBColor(0x4E, 0x9A, 0xF5)   # Biru cerah
C_PURPLE     = RGBColor(0xA855, 0xF7, 0x00)[0:3] if False else RGBColor(0xA8, 0x55, 0xF7)
C_WHITE      = RGBColor(0xFF, 0xFF, 0xFF)
C_TEXT       = RGBColor(0xE0, 0xE0, 0xEA)   # Teks utama (putih lembut)
C_TEXT_DIM   = RGBColor(0x99, 0x99, 0xAA)   # Teks sekunder
C_TEXT_DARK  = RGBColor(0x66, 0x66, 0x77)   # Teks redup
C_GRAD_TOP   = RGBColor(0x1A, 0x0A, 0x2E)   # Ungu gelap
C_GRAD_BOT   = RGBColor(0x0A, 0x14, 0x28)   # Biru gelap
C_GOLD       = RGBColor(0xFF, 0xD7, 0x00)   # Emas
C_FIRE_RED   = RGBColor(0xDC, 0x14, 0x3C)   # Merah api
C_FIRE_ORG   = RGBColor(0xFF, 0x45, 0x00)   # Oranye api

prs = Presentation()
prs.slide_width  = Inches(13.33)
prs.slide_height = Inches(7.5)
BLANK = prs.slide_layouts[6]

# ===================================================
# HELPER FUNCTIONS
# ===================================================

def bg(slide, color=C_BG_DARK):
    fill = slide.background.fill
    fill.solid()
    fill.fore_color.rgb = color

def rect(slide, l, t, w, h, color, alpha=None):
    shape = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(l), Inches(t), Inches(w), Inches(h))
    shape.fill.solid()
    shape.fill.fore_color.rgb = color
    shape.line.fill.background()
    if alpha is not None:
        shape.fill.fore_color.brightness = 0
    return shape

def rounded_rect(slide, l, t, w, h, color):
    shape = slide.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(l), Inches(t), Inches(w), Inches(h))
    shape.fill.solid()
    shape.fill.fore_color.rgb = color
    shape.line.fill.background()
    return shape

def circle(slide, l, t, size, color):
    shape = slide.shapes.add_shape(MSO_SHAPE.OVAL, Inches(l), Inches(t), Inches(size), Inches(size))
    shape.fill.solid()
    shape.fill.fore_color.rgb = color
    shape.line.fill.background()
    return shape

def txt(slide, text, l, t, w, h, sz=18, bold=False, color=C_WHITE, align=PP_ALIGN.LEFT, italic=False, font="Calibri"):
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

def multi_txt(slide, lines_data, l, t, w, h, default_sz=13, default_color=C_TEXT, spacing=1.15):
    """lines_data = list of (text, size, color, bold) or just string"""
    txBox = slide.shapes.add_textbox(Inches(l), Inches(t), Inches(w), Inches(h))
    tf = txBox.text_frame
    tf.word_wrap = True
    for i, item in enumerate(lines_data):
        if isinstance(item, str):
            text, sz, col, bld = item, default_sz, default_color, False
        else:
            text = item[0]
            sz = item[1] if len(item) > 1 else default_sz
            col = item[2] if len(item) > 2 else default_color
            bld = item[3] if len(item) > 3 else False
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.alignment = PP_ALIGN.LEFT
        p.space_after = Pt(2)
        run = p.add_run()
        run.text = text
        run.font.size = Pt(sz)
        run.font.color.rgb = col
        run.font.bold = bld
        run.font.name = "Calibri"
    return txBox

def header(slide, title, subtitle=None, num=None):
    """Header strip mewah dengan glow effect."""
    # Bar atas gradient-like
    rect(slide, 0, 0, 13.33, 1.25, C_BG_CARD)
    # Garis aksen bawah header
    rect(slide, 0, 1.2, 13.33, 0.06, C_ACCENT1)
    # Nomor slide di kiri (lingkaran)
    if num:
        circle(slide, 0.3, 0.25, 0.7, C_ACCENT1)
        txt(slide, str(num), 0.3, 0.28, 0.7, 0.65, sz=20, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)
        title_x = 1.2
    else:
        title_x = 0.5
    # Judul
    txt(slide, title, title_x, 0.15, 11, 0.55, sz=26, bold=True, color=C_WHITE, font="Calibri")
    if subtitle:
        txt(slide, subtitle, title_x, 0.72, 11, 0.4, sz=12, color=C_ACCENT2, italic=True)
    # Dekorasi kanan: garis tipis
    rect(slide, 12.0, 0.3, 1.0, 0.04, C_ACCENT1)
    rect(slide, 11.5, 0.55, 1.5, 0.04, C_ACCENT2)

def footer(slide, num, total=15):
    rect(slide, 0, 7.2, 13.33, 0.3, C_BG_CARD)
    txt(slide, "ZenBlade AR — Presentasi Proyek", 0.4, 7.22, 8, 0.25, sz=8, color=C_TEXT_DARK)
    txt(slide, f"Slide {num} / {total}", 12.0, 7.22, 1.2, 0.25, sz=8, color=C_TEXT_DARK, align=PP_ALIGN.RIGHT)

def card(slide, l, t, w, h, accent_color=C_ACCENT1, bg_color=C_BG_CARD):
    """Card dengan aksen kiri."""
    rounded_rect(slide, l, t, w, h, bg_color)
    rect(slide, l, t + 0.05, 0.06, h - 0.1, accent_color)

def icon_card(slide, l, t, w, h, icon, title, desc, accent=C_ACCENT1):
    """Card dengan icon besar, judul, dan deskripsi."""
    card(slide, l, t, w, h, accent)
    txt(slide, icon, l + 0.15, t + 0.1, 0.6, 0.5, sz=22, align=PP_ALIGN.CENTER)
    txt(slide, title, l + 0.8, t + 0.1, w - 1.0, 0.4, sz=13, bold=True, color=C_ACCENT2)
    txt(slide, desc, l + 0.8, t + 0.5, w - 1.0, h - 0.6, sz=10, color=C_TEXT)

TOTAL_SLIDES = 15

# ===================================================
# SLIDE 1 — COVER MEWAH
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)

# Panel dekoratif kiri
rect(s, 0, 0, 0.5, 7.5, C_FIRE_RED)
rect(s, 0.5, 0, 0.08, 7.5, C_ACCENT1)
rect(s, 0.58, 0, 0.04, 7.5, C_ACCENT2)

# Panel utama
rect(s, 0.8, 0, 12.53, 7.5, C_BG_CARD)

# Kotak judul besar
rect(s, 1.5, 0.8, 10.5, 0.06, C_ACCENT1)
txt(s, "🗡️  ZENBLADE AR", 1.5, 1.1, 11, 1.2, sz=56, bold=True, color=C_ACCENT1, font="Calibri")
txt(s, "SPATIAL FRUIT MASTER", 1.5, 2.3, 11, 0.7, sz=28, bold=True, color=C_WHITE, font="Calibri")
txt(s, "Game Augmented Reality berbasis Hand Tracking Real-Time", 1.5, 2.95, 11, 0.5, sz=15, color=C_TEXT_DIM, italic=True)
rect(s, 1.5, 3.5, 10.5, 0.06, C_ACCENT1)

# Deskripsi singkat
txt(s, "Proyek pembuatan aplikasi game edukasi berbasis teknologi Augmented Reality\nyang memanfaatkan pelacakan tangan (Hand Tracking) menggunakan kamera laptop.\nDibangun dengan Unity3D, Python, dan Google MediaPipe.", 
    1.5, 3.7, 10.5, 1.0, sz=12, color=C_TEXT_DIM)

# ANGGOTA KELOMPOK
rect(s, 1.5, 4.85, 10.5, 0.04, C_BG_CARD2)
txt(s, "ANGGOTA KELOMPOK", 1.5, 4.95, 10.5, 0.4, sz=12, bold=True, color=C_ACCENT2)

anggota = [
    ("Nazal Syamaidzar Mahendra",     "23.11.5547"),
    ("Muhammad Raihan Al Farizi",     "23.11.5548"),
    ("Dimas Bregas Khalis Sumarsana", "23.11.5539"),
    ("Wahid Nurrohim",                "23.11.5521"),
    ("Vendri Setyawan",               "23.11.5523"),
]
for i, (nama, nim) in enumerate(anggota):
    col_i = i % 3
    row_i = i // 3
    x = 1.5 + col_i * 3.55
    y = 5.35 + row_i * 0.5
    rounded_rect(s, x, y, 3.35, 0.42, C_BG_CARD2)
    txt(s, nama, x + 0.1, y + 0.01, 2.4, 0.2, sz=10, bold=True, color=C_WHITE)
    txt(s, nim, x + 0.1, y + 0.22, 2.4, 0.18, sz=9, color=C_ACCENT2)

# Badge teknologi
techs = [("Unity 3D", C_BLUE), ("Python", C_GREEN), ("MediaPipe", C_ACCENT1), ("C#", C_PURPLE), ("AR", C_RED)]
for i, (t, c) in enumerate(techs):
    x = 1.5 + i * 1.8
    rounded_rect(s, x, 6.5, 1.6, 0.38, c)
    txt(s, t, x, 6.51, 1.6, 0.36, sz=11, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)

footer(s, 1, TOTAL_SLIDES)

# ===================================================
# SLIDE 2 — DAFTAR ISI
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "📋  Daftar Isi", "Struktur & Alur Presentasi", num=None)

items = [
    ("01", "Latar Belakang",           "Permasalahan & motivasi pengembangan proyek", C_RED),
    ("02", "Tujuan Proyek",            "Tujuan yang ingin dicapai dari proyek ini", C_ACCENT1),
    ("03", "Manfaat Proyek",           "Dampak positif bagi pengguna & teknologi", C_GREEN),
    ("04", "Teknologi yang Digunakan", "Stack teknologi & tools pengembangan", C_BLUE),
    ("05", "Arsitektur Sistem",        "Diagram komponen & alur data keseluruhan", C_PURPLE),
    ("06", "Fitur Unggulan",           "Highlight fitur utama game ZenBlade AR", C_ACCENT2),
    ("07", "Alur Program (Flowchart)", "Diagram alur logika program step-by-step", C_RED),
    ("08", "Implementasi Kode",        "Penjelasan teknis kode Python & C# kunci", C_ACCENT1),
    ("09", "Implementasi Kode (2)",    "Kode Unity game logic & blade tracking", C_ACCENT1),
    ("10", "Tampilan Game",            "Screenshot antarmuka & gameplay", C_GREEN),
    ("11", "Demo Langsung",            "Live demonstration ZenBlade AR", C_BLUE),
    ("12", "Tantangan & Solusi",       "Hambatan teknis & cara mengatasinya", C_PURPLE),
    ("13", "Pengujian",                "Hasil pengujian fungsional & performa", C_ACCENT2),
    ("14", "Kesimpulan & Saran",       "Ringkasan hasil & rekomendasi pengembangan", C_RED),
    ("15", "Penutup",                  "Ucapan terima kasih & sesi tanya jawab", C_ACCENT1),
]

cols = [items[:8], items[8:]]
col_x = [0.3, 6.8]
for ci, col in enumerate(cols):
    for ri, (num, title, sub, color) in enumerate(col):
        y = 1.45 + ri * 0.72
        x = col_x[ci]
        # Nomor
        rounded_rect(s, x, y, 0.55, 0.58, color)
        txt(s, num, x, y + 0.02, 0.55, 0.55, sz=16, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)
        # Card
        rounded_rect(s, x + 0.6, y, 5.7, 0.58, C_BG_CARD)
        txt(s, title, x + 0.72, y + 0.02, 5.4, 0.28, sz=12, bold=True, color=C_WHITE)
        txt(s, sub, x + 0.72, y + 0.3, 5.4, 0.25, sz=9, color=C_TEXT_DIM, italic=True)

footer(s, 2, TOTAL_SLIDES)

# ===================================================
# SLIDE 3 — LATAR BELAKANG (DETAIL)
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Latar Belakang", "Permasalahan & Motivasi Pengembangan Proyek", num=1)

# Kolom kiri: MASALAH
card(s, 0.3, 1.4, 6.2, 5.7, C_RED, C_BG_CARD)
txt(s, "❌  Permasalahan yang Ditemukan", 0.5, 1.5, 5.8, 0.4, sz=14, bold=True, color=C_RED)
rect(s, 0.5, 1.92, 5.8, 0.03, C_RED)

masalah = [
    ("Metode Belajar Konvensional Tidak Efektif",
     "Pembelajaran di kelas masih banyak menggunakan metode ceramah satu arah yang\nmembuat siswa pasif dan kurang terlibat secara aktif dalam proses belajar."),
    ("Game Edukasi yang Ada Kurang Imersif",
     "Kebanyakan game edukasi hanya berbasis layar sentuh atau keyboard/mouse, belum\nada yang memanfaatkan interaksi tubuh langsung untuk pengalaman yang lebih menarik."),
    ("Teknologi AR Belum Banyak Dimanfaatkan",
     "Padahal setiap laptop sudah memiliki kamera bawaan, namun potensi ini belum\ndimanfaatkan untuk menciptakan pengalaman Augmented Reality yang interaktif."),
    ("Hambatan Distribusi Aplikasi AR",
     "Aplikasi AR biasanya membutuhkan instalasi framework yang rumit (Python, library AI)\nyang menjadi hambatan bagi pengguna awam untuk mencoba teknologi ini."),
]
for i, (judul, desc) in enumerate(masalah):
    y = 2.05 + i * 0.92
    txt(s, f"▸ {judul}", 0.5, y, 5.9, 0.3, sz=11, bold=True, color=C_ACCENT2)
    txt(s, desc, 0.65, y + 0.3, 5.7, 0.6, sz=9, color=C_TEXT_DIM)

# Kolom kanan: SOLUSI
card(s, 6.8, 1.4, 6.2, 5.7, C_GREEN, C_BG_CARD)
txt(s, "✅  Solusi: ZenBlade AR", 7.0, 1.5, 5.8, 0.4, sz=14, bold=True, color=C_GREEN)
rect(s, 7.0, 1.92, 5.8, 0.03, C_GREEN)

solusi = [
    ("Game AR Interaktif dengan Hand Tracking",
     "Membangun game yang melacak gerakan tangan pemain secara real-time menggunakan\nkamera laptop — tanpa controller tambahan, cukup tangan kosong di depan kamera."),
    ("Augmented Reality di Layar Laptop",
     "Video kamera langsung ditampilkan sebagai background game, buah-buahan virtual\nmuncul di atas gambar dunia nyata — menciptakan efek AR yang imersif."),
    ("Teknologi AI untuk Pelacakan Tangan",
     "Menggunakan Google MediaPipe, library Computer Vision berbasis AI yang mampu\nmendeteksi 21 titik landmark tangan dengan akurasi tinggi secara real-time."),
    ("Distribusi Mudah: Satu File Installer",
     "Seluruh aplikasi (game + AI hand tracker) dikemas menjadi satu file installer\n.exe yang bisa dijalankan di laptop manapun tanpa instal Python atau Unity."),
]
for i, (judul, desc) in enumerate(solusi):
    y = 2.05 + i * 0.92
    txt(s, f"▸ {judul}", 7.0, y, 5.9, 0.3, sz=11, bold=True, color=C_ACCENT2)
    txt(s, desc, 7.15, y + 0.3, 5.7, 0.6, sz=9, color=C_TEXT_DIM)

footer(s, 3, TOTAL_SLIDES)

# ===================================================
# SLIDE 4 — TUJUAN PROYEK (DETAIL)
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Tujuan Proyek", "Target Capaian yang Ingin Diraih", num=2)

tujuan_detail = [
    ("🎯", "Membangun Game AR berbasis Hand Tracking",
     "Merancang dan mengimplementasikan sebuah game Augmented Reality yang menggunakan\nkamera laptop sebagai perangkat input utama. Pemain menggerakkan tangan di depan\nkamera untuk menebas buah-buahan virtual yang muncul di layar, tanpa memerlukan\nhardware tambahan seperti controller, sensor khusus, atau headset VR.",
     C_ACCENT1),
    ("🤖", "Mengimplementasikan AI Computer Vision",
     "Menggunakan library Google MediaPipe untuk mendeteksi dan melacak 21 titik\nlandmark tangan secara real-time. Sistem AI ini mampu mengenali posisi ujung\njari telunjuk (landmark ke-8) yang digunakan sebagai posisi blade/pedang virtual\ndi dalam game dengan latency rendah (<50ms).",
     C_BLUE),
    ("🔗", "Mengintegrasikan Python dengan Unity3D",
     "Membangun arsitektur client-server di mana Python bertindak sebagai AI Bridge\nServer yang memproses video kamera dan mengirimkan data koordinat tangan via\nprotokol TCP/IP Socket ke Unity3D sebagai Game Client. Komunikasi berjalan\ndi localhost:5005 dengan format data biner kustom.",
     C_GREEN),
    ("📦", "Menghasilkan Aplikasi Installer Mandiri",
     "Mengompilasi seluruh sistem (Python runtime + MediaPipe models + Unity game)\nmenjadi satu file installer .exe menggunakan PyInstaller dan C# compiler.\nAplikasi dapat diinstal dan dijalankan di komputer target tanpa perlu menginstal\nPython, Unity, atau dependency lainnya secara terpisah.",
     C_PURPLE),
]

for i, (icon, judul, desc, color) in enumerate(tujuan_detail):
    y = 1.4 + i * 1.5
    card(s, 0.3, y, 12.7, 1.35, color, C_BG_CARD)
    # Icon circle
    circle(s, 0.5, y + 0.18, 0.6, color)
    txt(s, icon, 0.5, y + 0.2, 0.6, 0.55, sz=20, align=PP_ALIGN.CENTER)
    # Nomor tujuan
    txt(s, f"Tujuan {i+1}", 1.25, y + 0.08, 2, 0.3, sz=10, color=color, bold=True)
    # Judul
    txt(s, judul, 1.25, y + 0.3, 11.5, 0.35, sz=14, bold=True, color=C_WHITE)
    # Deskripsi
    txt(s, desc, 1.25, y + 0.65, 11.5, 0.7, sz=10, color=C_TEXT)

footer(s, 4, TOTAL_SLIDES)

# ===================================================
# SLIDE 5 — MANFAAT PROYEK
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Manfaat Proyek", "Dampak Positif bagi Pengguna & Pendidikan", num=3)

manfaat = [
    ("🎓", "Manfaat Edukatif",
     [
         "Meningkatkan motivasi belajar siswa melalui pendekatan gamifikasi",
         "Menyediakan media pembelajaran interaktif yang melibatkan gerak tubuh (kinesthetic learning)",
         "Memperkenalkan konsep teknologi AI dan AR kepada pelajar secara langsung dan menyenangkan",
         "Informasi nutrisi buah ditampilkan saat buah ditebas — menambah wawasan kesehatan",
     ], C_GREEN),
    ("💻", "Manfaat Teknologis",
     [
         "Membuktikan bahwa AR bisa berjalan di laptop biasa tanpa hardware khusus",
         "Mengimplementasikan integrasi Python + Unity melalui TCP Socket sebagai referensi arsitektur",
         "Menunjukkan kemampuan MediaPipe untuk real-time hand tracking di aplikasi game",
         "Menghasilkan pipeline packaging (PyInstaller + C# installer) yang bisa direplikasi",
     ], C_BLUE),
    ("🎮", "Manfaat Praktis",
     [
         "Pengalaman gaming unik yang menggunakan tubuh sendiri sebagai controller",
         "Mudah didistribusikan — satu file installer tanpa dependency tambahan",
         "Bisa digunakan sebagai demo teknologi di pameran, seminar, atau open house sekolah",
         "Melatih koordinasi tangan-mata dan refleks melalui mekanisme permainan yang aktif",
     ], C_ACCENT1),
]

for i, (icon, judul, points, color) in enumerate(manfaat):
    x = 0.3 + i * 4.3
    card(s, x, 1.4, 4.05, 5.6, color, C_BG_CARD)
    # Icon besar
    circle(s, x + 1.45, 1.55, 0.7, color)
    txt(s, icon, x + 1.45, 1.58, 0.7, 0.65, sz=24, align=PP_ALIGN.CENTER)
    # Judul
    txt(s, judul, x + 0.2, 2.35, 3.6, 0.4, sz=15, bold=True, color=color, align=PP_ALIGN.CENTER)
    rect(s, x + 0.4, 2.75, 3.2, 0.03, color)
    # Poin-poin
    for j, point in enumerate(points):
        txt(s, f"✦  {point}", x + 0.2, 2.9 + j * 0.95, 3.7, 0.9, sz=10, color=C_TEXT)

footer(s, 5, TOTAL_SLIDES)

# ===================================================
# SLIDE 6 — TEKNOLOGI (DETAIL)
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Teknologi yang Digunakan", "Tech Stack & Tools Pengembangan", num=4)

techs_data = [
    ("🎮", "Unity 3D (2022.3 LTS)", "Game Engine Utama",
     "Engine utama untuk rendering grafis 2D, physics engine\n(Rigidbody2D, collision detection), manajemen scene,\nUI system (Canvas, Text), particle system, dan trail\nrenderer. Bahasa pemrograman: C#.", C_BLUE),
    ("🐍", "Python 3.11", "AI Bridge Server",
     "Runtime untuk menjalankan MediaPipe dan OpenCV.\nMenangkap frame video dari webcam, memproses deteksi\ntangan, dan mengirim data koordinat + frame JPEG\nvia TCP socket ke Unity game client.", C_GREEN),
    ("👁️", "Google MediaPipe", "Computer Vision AI",
     "Library deep learning Google yang mendeteksi 21 titik\nlandmark tangan dari stream video webcam secara\nreal-time. Model TFLite ~10MB, akurasi tinggi,\ndan berjalan efisien di CPU tanpa GPU khusus.", C_ACCENT1),
    ("📡", "TCP/IP Socket", "Protokol Komunikasi",
     "Komunikasi inter-process antara Python (server) dan\nUnity (client) di localhost:5005. Data dikirim dalam\nformat biner custom: header 4-byte length + payload\n(JPEG frame + JSON landmark koordinat).", C_PURPLE),
    ("📦", "PyInstaller", "Bundling Python → EXE",
     "Tool untuk mengkompilasi Python script beserta seluruh\ndependency (MediaPipe, OpenCV, model .tflite) menjadi\nfolder distribusi mandiri yang bisa jalan tanpa\nPython terinstal di komputer target.", C_RED),
    ("🔧", "C# Compiler (csc)", "Custom Installer Builder",
     "Menggunakan compiler C# bawaan .NET Framework untuk\nmembuat installer .exe kustom yang mengekstrak game\n+ ar_bridge, membuat shortcut desktop, dan mendaftarkan\nentry di Control Panel untuk uninstall.", C_ACCENT2),
]

for i, (icon, name, role, desc, color) in enumerate(techs_data):
    col = i % 3
    row = i // 3
    x = 0.3 + col * 4.3
    y = 1.4 + row * 3.0
    card(s, x, y, 4.05, 2.8, color, C_BG_CARD)
    # Icon
    circle(s, x + 0.15, y + 0.15, 0.55, color)
    txt(s, icon, x + 0.15, y + 0.17, 0.55, 0.5, sz=20, align=PP_ALIGN.CENTER)
    # Nama & Role
    txt(s, name, x + 0.8, y + 0.15, 3.0, 0.35, sz=12, bold=True, color=C_WHITE)
    txt(s, role, x + 0.8, y + 0.48, 3.0, 0.25, sz=9, color=color, italic=True)
    rect(s, x + 0.15, y + 0.78, 3.7, 0.02, RGBColor(0x33,0x33,0x44))
    # Deskripsi
    txt(s, desc, x + 0.15, y + 0.88, 3.8, 1.85, sz=9, color=C_TEXT)

footer(s, 6, TOTAL_SLIDES)

# ===================================================
# SLIDE 7 — ARSITEKTUR SISTEM (DETAIL)
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Arsitektur Sistem", "Diagram Komponen & Alur Data", num=5)

# Diagram blok horizontal
comps = [
    ("📷", "WEBCAM\nLAPTOP", "Kamera bawaan\nmenangkap video\n30 FPS", C_RED),
    ("🐍", "PYTHON\nAR BRIDGE", "MediaPipe Hands\nmendeteksi tangan\n21 landmarks", C_GREEN),
    ("📡", "TCP/IP\nSOCKET", "localhost:5005\ndata biner\nJPEG + JSON", C_PURPLE),
    ("🎮", "UNITY\nGAME ENGINE", "Render AR scene\nPhysics + VFX\nGameplay logic", C_BLUE),
    ("🖥️", "OUTPUT\nLAYAR", "Background webcam\n+ buah virtual\n+ efek partikel", C_ACCENT1),
]

bw = 2.15
gap = 0.32
sx = 0.3

for i, (icon, name, desc, color) in enumerate(comps):
    x = sx + i * (bw + gap)
    # Main box
    rounded_rect(s, x, 1.6, bw, 2.8, C_BG_CARD)
    rect(s, x, 1.6, bw, 0.05, color)
    # Icon
    circle(s, x + bw/2 - 0.3, 1.75, 0.6, color)
    txt(s, icon, x + bw/2 - 0.3, 1.78, 0.6, 0.55, sz=22, align=PP_ALIGN.CENTER)
    # Nama
    txt(s, name, x, 2.5, bw, 0.6, sz=12, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)
    # Deskripsi
    txt(s, desc, x + 0.1, 3.15, bw - 0.2, 1.1, sz=9, color=C_TEXT, align=PP_ALIGN.CENTER)
    # Panah →
    if i < len(comps) - 1:
        ax = x + bw + 0.02
        txt(s, "▶", ax, 2.7, gap, 0.5, sz=18, color=C_ACCENT2, align=PP_ALIGN.CENTER)

# Penjelasan detail bawah
card(s, 0.3, 4.7, 12.7, 2.5, C_ACCENT1, C_BG_CARD)
txt(s, "📖  Penjelasan Detail Alur Data", 0.55, 4.8, 12, 0.4, sz=14, bold=True, color=C_ACCENT1)
rect(s, 0.55, 5.2, 12.2, 0.02, RGBColor(0x33,0x33,0x44))

steps_detail = [
    ("STEP 1", "Webcam menangkap frame video 640×480 pada 30 FPS dan mengirimkannya ke MediaPipe untuk diproses.", C_RED),
    ("STEP 2", "MediaPipe Hands memproses setiap frame menggunakan model TFLite — mendeteksi tangan dan mengembalikan 21 koordinat (x,y,z) landmark.", C_GREEN),
    ("STEP 3", "Python mengenkode frame sebagai JPEG dan mengemas bersama koordinat landmark dalam format biner, lalu mengirim via TCP ke port 5005.", C_PURPLE),
    ("STEP 4", "Unity ARBridgeClient menerima data di background thread, mendekode JPEG ke Texture2D, dan mengkonversi koordinat landmark ke world space.", C_BLUE),
    ("STEP 5", "Blade virtual mengikuti posisi jari telunjuk (landmark 8) dengan smoothing. Collision detection menangani interaksi blade ↔ buah/bom.", C_ACCENT1),
]
for i, (step, desc, color) in enumerate(steps_detail):
    y = 5.28 + i * 0.36
    rounded_rect(s, 0.55, y, 0.7, 0.3, color)
    txt(s, step, 0.55, y, 0.7, 0.3, sz=8, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)
    txt(s, desc, 1.35, y, 11.4, 0.3, sz=9, color=C_TEXT)

footer(s, 7, TOTAL_SLIDES)

# ===================================================
# SLIDE 8 — FITUR UNGGULAN
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Fitur Unggulan", "Highlight Fitur Utama Game ZenBlade AR", num=6)

features = [
    ("🖐️", "Hand Tracking Real-Time",
     "Melacak 21 titik landmark tangan secara real-time menggunakan AI Google MediaPipe.\nCukup gerakkan jari telunjuk di depan kamera — tidak perlu controller!", C_GREEN),
    ("🔥", "Trail Api Merah-Oranye",
     "Efek visual trail pedang berwarna gradasi merah → oranye → kuning yang mengikuti\ngerakan jari. Menggunakan gradient 5-titik dengan alpha fade di ujung.", C_ACCENT1),
    ("💥", "Slash Splash Effect",
     "20-35 percikan partikel api menyemprot ke arah sabetan saat tangan bergerak\ncepat (>1.5 unit/detik). Arah partikel mengikuti vektor gerakan tangan.", C_RED),
    ("🍉", "Buah 3D dengan Animasi",
     "Semangka, apel, dan jeruk dengan animasi bobbing (naik-turun) dan spin\n(rotasi). Saat ditebas: terbelah dua + cipratan jus partikel berwarna.", C_GREEN),
    ("💣", "Bom Berbahaya",
     "Bom muncul di antara buah-buahan. Jika terkena, game langsung berakhir\ndengan efek ledakan partikel dramatis dan getaran layar.", C_RED),
    ("🏆", "Sistem Combo x10",
     "Tebas beruntun mendapat multiplier combo (x2, x3... hingga x10!).\nAda teks announcer besar: GOOD!, AMAZING!, LEGENDARY!, GODLIKE!", C_ACCENT2),
    ("📊", "Skor & High Score",
     "Sistem skor real-time dengan popup animasi (+10, +20) dan penyimpanan\nhigh score persisten di PlayerPrefs. High score ditampilkan di menu.", C_BLUE),
    ("🚀", "Installer Mandiri (.exe)",
     "Satu file installer <500MB yang memuat seluruh game + AI tracker.\nDapat diinstal di laptop manapun tanpa install Python atau Unity.", C_PURPLE),
]

for i, (icon, title, desc, color) in enumerate(features):
    col = i % 2
    row = i // 2
    x = 0.3 + col * 6.55
    y = 1.4 + row * 1.48
    card(s, x, y, 6.3, 1.32, color, C_BG_CARD)
    txt(s, icon, x + 0.15, y + 0.25, 0.6, 0.6, sz=24, align=PP_ALIGN.CENTER)
    txt(s, title, x + 0.85, y + 0.1, 5.2, 0.35, sz=13, bold=True, color=color)
    txt(s, desc, x + 0.85, y + 0.48, 5.2, 0.8, sz=9, color=C_TEXT)

footer(s, 8, TOTAL_SLIDES)

# ===================================================
# SLIDE 9 — FLOWCHART
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Alur Program (Flowchart)", "Diagram Alur Logika Sistem ZenBlade AR", num=7)

# Flowchart vertikal di kiri
fc_items = [
    ("MULAI", "Jalankan run_game.bat", C_GREEN, True),
    ("Python AR Bridge aktif", "Webcam ON, MediaPipe siap", C_BG_CARD2, False),
    ("Unity Game dimulai", "Koneksi TCP ke Python", C_BG_CARD2, False),
    ("Tangan terdeteksi?", "MediaPipe cari landmark", C_ACCENT1, True),
    ("Blade ikuti jari telunjuk", "Posisi smoothed + trail", C_BG_CARD2, False),
    ("Blade sentuh buah/bom?", "Collision detection Unity", C_ACCENT1, True),
    ("BUAH: Skor +10~20", "Efek tebas + jus + combo", C_BLUE, False),
    ("BOM: Game Over!", "Ledakan + getar layar", C_RED, False),
    ("SELESAI / Main Lagi", "Highscore tersimpan", C_GREEN, True),
]

fc_x = 0.5
fc_w = 4.0
fc_h_item = 0.55
fc_gap = 0.12

for i, (title, desc, color, is_special) in enumerate(fc_items):
    y = 1.4 + i * (fc_h_item + fc_gap)
    if is_special:
        rounded_rect(s, fc_x, y, fc_w, fc_h_item, color)
    else:
        rounded_rect(s, fc_x, y, fc_w, fc_h_item, C_BG_CARD)
        rect(s, fc_x, y, 0.05, fc_h_item, color)
    txt_color = C_WHITE if is_special else C_WHITE
    txt(s, title, fc_x + 0.15, y + 0.02, 2.2, 0.28, sz=10, bold=True, color=txt_color)
    txt(s, desc, fc_x + 0.15, y + 0.28, 3.6, 0.24, sz=8, color=C_TEXT_DIM)
    # Panah
    if i < len(fc_items) - 1:
        txt(s, "▼", fc_x + fc_w/2 - 0.15, y + fc_h_item - 0.02, 0.3, 0.18, sz=10, color=C_ACCENT2, align=PP_ALIGN.CENTER)

# Label keputusan
txt(s, "TIDAK → Loop kembali\n(tunggu tangan)", 4.7, 1.4 + 3*(fc_h_item+fc_gap), 2.2, 0.5, sz=8, color=C_TEXT_DIM, italic=True)
txt(s, "TIDAK → Lanjut main\n(buah baru muncul)", 4.7, 1.4 + 5*(fc_h_item+fc_gap), 2.2, 0.5, sz=8, color=C_TEXT_DIM, italic=True)

# Penjelasan kanan
card(s, 5.2, 1.4, 7.8, 5.7, C_ACCENT1, C_BG_CARD)
txt(s, "📖  Penjelasan Detail Alur", 5.4, 1.5, 7.4, 0.4, sz=14, bold=True, color=C_ACCENT1)
rect(s, 5.4, 1.9, 7.4, 0.02, RGBColor(0x33,0x33,0x44))

penjelasan_fc = [
    ("1. Inisialisasi Sistem",
     "Saat run_game.bat dijalankan, pertama-tama Python AR Bridge Server diaktifkan.\nServer ini menginisialisasi webcam dan model MediaPipe Hands. Setelah 2 detik,\nUnity game executable diluncurkan dan langsung mencoba koneksi TCP ke port 5005."),
    ("2. Loop Deteksi Tangan",
     "Setiap frame (30 FPS), Python menangkap gambar dari webcam dan memprosesnya\nmelalui MediaPipe. Jika tangan terdeteksi, koordinat 21 landmark dikirim ke\nUnity. Jika tidak, Unity menyembunyikan blade dan menunggu deteksi."),
    ("3. Gameplay Loop",
     "Buah-buahan muncul (spawn) dari bawah layar dengan kecepatan acak. Pemain\nmengerakkan tangan untuk menebas buah — blade mengikuti ujung jari telunjuk.\nCollision detection Unity mendeteksi saat blade menyentuh buah atau bom."),
    ("4. Penentuan Hasil",
     "Buah ditebas: skor bertambah, efek cipratan jus dan combo multiplier. Bom\nterkena: game over dengan efek ledakan. Saat game over, high score disimpan\ndan pemain bisa menebas buah START untuk memulai lagi."),
]
for i, (judul, desc) in enumerate(penjelasan_fc):
    y = 2.0 + i * 1.32
    txt(s, judul, 5.4, y, 7.4, 0.3, sz=11, bold=True, color=C_ACCENT2)
    txt(s, desc, 5.4, y + 0.3, 7.4, 1.0, sz=9, color=C_TEXT)

footer(s, 9, TOTAL_SLIDES)

# ===================================================
# SLIDE 10 — IMPLEMENTASI KODE (1)
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Implementasi Kode (1/2)", "Python AR Bridge — Deteksi Tangan & Pengiriman Data", num=8)

# Blok kode 1: MediaPipe Detection
card(s, 0.3, 1.4, 12.7, 2.8, C_GREEN, C_BG_CARD)
txt(s, "📄  ar_bridge.py — Deteksi Tangan dengan MediaPipe", 0.55, 1.5, 12, 0.4, sz=13, bold=True, color=C_GREEN)
rect(s, 0.55, 1.9, 12.2, 0.02, RGBColor(0x33,0x33,0x44))

code1 = """# Inisialisasi MediaPipe Hands dengan parameter optimal
hands = mp.solutions.hands.Hands(
    max_num_hands=1,              # Hanya deteksi 1 tangan (performa lebih baik)
    min_detection_confidence=0.7,  # Confidence threshold 70%
    min_tracking_confidence=0.5    # Tracking threshold 50%
)

# Proses setiap frame dari webcam
ret, frame = cap.read()
rgb_frame = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)
results = hands.process(rgb_frame)

# Ambil koordinat 21 landmark jika tangan terdeteksi
if results.multi_hand_landmarks:
    landmark = results.multi_hand_landmarks[0]
    index_tip = landmark.landmark[8]  # Landmark 8 = ujung jari telunjuk"""

rounded_rect(s, 0.55, 1.98, 7.5, 2.1, C_BG_CODE)
txt(s, code1, 0.65, 2.0, 7.3, 2.05, sz=8, color=C_GREEN, font="Consolas")

# Penjelasan kanan
txt(s, "💡 Penjelasan:", 8.3, 1.98, 4.5, 0.3, sz=11, bold=True, color=C_ACCENT2)
penj1 = """MediaPipe Hands adalah library Computer Vision dari Google yang menggunakan model deep learning (TFLite) untuk mendeteksi tangan.

Model ini mengidentifikasi 21 titik (landmark) pada tangan: dari pergelangan (0) hingga ujung setiap jari (4, 8, 12, 16, 20).

Kita mengambil landmark ke-8 (INDEX_FINGER_TIP) sebagai posisi blade karena jari telunjuk paling intuitif untuk "menebas".

Koordinat yang dihasilkan adalah normalized (0.0 - 1.0), yang kemudian akan dikonversi ke koordinat layar Unity."""
txt(s, penj1, 8.3, 2.3, 4.5, 1.75, sz=8, color=C_TEXT)

# Blok kode 2: TCP Send
card(s, 0.3, 4.4, 12.7, 2.8, C_PURPLE, C_BG_CARD)
txt(s, "📄  ar_bridge.py — Pengiriman Data via TCP Socket", 0.55, 4.5, 12, 0.4, sz=13, bold=True, color=C_PURPLE)
rect(s, 0.55, 4.9, 12.2, 0.02, RGBColor(0x33,0x33,0x44))

code2 = """# Encode frame kamera sebagai JPEG (kompresi untuk kecepatan)
_, jpeg_bytes = cv2.imencode('.jpg', frame, [cv2.IMWRITE_JPEG_QUALITY, 80])

# Kirim header: panjang data (4 bytes, big-endian)
data_length = len(jpeg_bytes) + len(landmark_json)
conn.sendall(data_length.to_bytes(4, 'big'))

# Kirim payload: JPEG frame + koordinat landmark
conn.sendall(jpeg_bytes)
conn.sendall(landmark_json.encode('utf-8'))

# Server TCP berjalan di localhost:5005
server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server.bind(('127.0.0.1', 5005))
server.listen(1)  # Tunggu 1 koneksi dari Unity"""

rounded_rect(s, 0.55, 4.98, 7.5, 2.1, C_BG_CODE)
txt(s, code2, 0.65, 5.0, 7.3, 2.05, sz=8, color=RGBColor(0xC0,0x90,0xFF), font="Consolas")

txt(s, "💡 Penjelasan:", 8.3, 4.98, 4.5, 0.3, sz=11, bold=True, color=C_ACCENT2)
penj2 = """Data dikirim dalam format biner kustom melalui TCP Socket:

[4 bytes header: panjang total data]
[N bytes: frame JPEG terkompresi]  
[M bytes: JSON koordinat landmark]

Mengapa TCP dan bukan UDP?
→ TCP menjamin urutan data dan tidak ada packet loss, penting karena kita mengirim frame gambar yang harus lengkap.

Mengapa JPEG dan bukan raw pixels?
→ Kompresi JPEG mengecilkan ukuran frame ~10x, mengurangi bandwidth dan latency pengiriman data."""
txt(s, penj2, 8.3, 5.3, 4.5, 1.75, sz=8, color=C_TEXT)

footer(s, 10, TOTAL_SLIDES)

# ===================================================
# SLIDE 11 — IMPLEMENTASI KODE (2)
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Implementasi Kode (2/2)", "Unity C# — Game Logic, Blade Tracking & Collision", num=9)

# Blok kode 3: ARBridgeClient
card(s, 0.3, 1.4, 12.7, 2.8, C_BLUE, C_BG_CARD)
txt(s, "📄  ARBridgeClient.cs — Konversi Koordinat & Smoothing", 0.55, 1.5, 12, 0.4, sz=13, bold=True, color=C_BLUE)
rect(s, 0.55, 1.9, 12.2, 0.02, RGBColor(0x33,0x33,0x44))

code3 = """// Terima data dari Python di background thread
byte[] imageBytes;
lock (frameLock) { imageBytes = latestJpegBytes; }
webcamTexture.LoadImage(imageBytes);  // Decode JPEG → Texture2D

// Konversi koordinat normalized → Unity world space
float unityX = indexTip.x;          // X langsung (0.0 - 1.0)
float unityY = 1.0f - indexTip.y;   // Y dibalik (MediaPipe: Y=0 atas)
Vector3 screenPos = new Vector3(unityX * Screen.width, unityY * Screen.height, 10f);
Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

// Smoothing: SmoothDamp agar gerakan halus, bukan patah-patah
smoothedPosition = Vector3.SmoothDamp(
    smoothedPosition, rawTargetPosition,
    ref smoothVelocity, smoothTime);  // smoothTime = 0.06 detik"""

rounded_rect(s, 0.55, 1.98, 7.5, 2.1, C_BG_CODE)
txt(s, code3, 0.65, 2.0, 7.3, 2.05, sz=8, color=RGBColor(0x80,0xD0,0xFF), font="Consolas")

txt(s, "💡 Penjelasan:", 8.3, 1.98, 4.5, 0.3, sz=11, bold=True, color=C_ACCENT2)
penj3 = """Unity menerima data di background thread (Thread-safe) menggunakan lock mutex untuk menghindari race condition.

Frame JPEG di-decode menjadi Texture2D yang ditampilkan pada Quad background (world-space, Z=9).

Koordinat MediaPipe (0.0-1.0) dikonversi ke pixel layar lalu ke Unity world space menggunakan ScreenToWorldPoint.

Catatan: sumbu Y harus dibalik karena MediaPipe menggunakan Y=0 di atas sedangkan Unity Y=0 di bawah.

Vector3.SmoothDamp memberikan efek pergerakan yang halus dan natural, mengurangi jitter dari noise sensor kamera."""
txt(s, penj3, 8.3, 2.3, 4.5, 1.75, sz=8, color=C_TEXT)

# Blok kode 4: Blade collision
card(s, 0.3, 4.4, 12.7, 2.8, C_ACCENT1, C_BG_CARD)
txt(s, "📄  Fruit.cs — Collision Detection & Efek Tebasan", 0.55, 4.5, 12, 0.4, sz=13, bold=True, color=C_ACCENT1)
rect(s, 0.55, 4.9, 12.2, 0.02, RGBColor(0x33,0x33,0x44))

code4 = """// Deteksi collision antara blade dan buah (Trigger-based)
void OnTriggerEnter2D(Collider2D other) {
    if (other.CompareTag("Blade") && !isSliced) {
        isSliced = true;
        
        // 1. Tampilkan belahan buah (spawn 2 half-prefab)
        Instantiate(slicedHalfPrefab, transform.position, randomRotation);
        
        // 2. Semprotkan jus partikel berwarna
        Instantiate(juiceParticlePrefab, transform.position, Quaternion.identity);
        
        // 3. Tambah skor via GameManager
        GameManager.Instance.OnFruitSliced(scoreValue, transform.position);
        
        // 4. Hancurkan buah utuh
        Destroy(gameObject);
    }
}"""

rounded_rect(s, 0.55, 4.98, 7.5, 2.1, C_BG_CODE)
txt(s, code4, 0.65, 5.0, 7.3, 2.05, sz=8, color=RGBColor(0xFF,0xC0,0x80), font="Consolas")

txt(s, "💡 Penjelasan:", 8.3, 4.98, 4.5, 0.3, sz=11, bold=True, color=C_ACCENT2)
penj4 = """Unity menggunakan sistem collision 2D berbasis Trigger. Blade memiliki CircleCollider2D (radius=2.0) yang sangat besar agar mudah menebas buah.

Saat blade menyentuh buah (OnTriggerEnter2D):
1. Buah utuh dihancurkan (Destroy)
2. Dua half-prefab di-spawn dengan rotasi acak → efek terbelah dua
3. Partikel jus berwarna sesuai buah (merah/kuning/oranye) disemprotkan
4. Skor ditambahkan dengan popup animasi (+10, +20)
5. Combo manager menambah multiplier jika tebasan beruntun

Flag isSliced mencegah double-hit agar satu buah hanya bisa ditebas sekali."""
txt(s, penj4, 8.3, 5.3, 4.5, 1.75, sz=8, color=C_TEXT)

footer(s, 11, TOTAL_SLIDES)

# ===================================================
# SLIDE 12 — TAMPILAN GAME
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Tampilan Game", "Screenshot Antarmuka & Gameplay ZenBlade AR", num=10)

# Karena tidak bisa embed gambar dari file, buat placeholder card yang menunjukkan area screenshot
screens = [
    ("📸  Menu Utama", "Layar awal dengan judul \"ZENBLADE AR\", highscore, dan buah START.\nBackground menampilkan feed kamera webcam langsung.\nPemain menebas buah START untuk memulai permainan.", C_ACCENT1),
    ("🎮  Gameplay In-Action", "Buah-buahan (semangka, apel, jeruk) muncul dari bawah layar.\nTrail api merah-oranye mengikuti gerakan jari pemain.\nPercikan slash splash menyemprot saat tebasan cepat.", C_GREEN),
    ("💥  Efek Tebasan Buah", "Saat buah ditebas: terbelah dua, cipratan jus berwarna,\nskor popup (+10/+20) muncul di posisi tebasan,\ncombo multiplier bertambah (x2, x3... x10).", C_BLUE),
    ("💣  Game Over (Bom)", "Efek ledakan partikel merah-oranye saat bom terkena.\nLayar bergetar (Camera Shake). Skor akhir ditampilkan.\nBuah START muncul kembali untuk main lagi.", C_RED),
]

for i, (judul, desc, color) in enumerate(screens):
    col = i % 2
    row = i // 2
    x = 0.3 + col * 6.55
    y = 1.4 + row * 2.95
    # Frame screenshot
    rounded_rect(s, x, y, 6.3, 2.75, C_BG_CARD)
    rect(s, x, y, 6.3, 0.05, color)
    # Judul
    txt(s, judul, x + 0.15, y + 0.12, 5.8, 0.35, sz=13, bold=True, color=color)
    rect(s, x + 0.15, y + 0.5, 5.9, 0.02, RGBColor(0x33,0x33,0x44))
    # Deskripsi
    txt(s, desc, x + 0.15, y + 0.6, 5.9, 2.0, sz=10, color=C_TEXT)
    # Label
    rounded_rect(s, x + 4.8, y + 2.25, 1.3, 0.35, color)
    txt(s, f"Screen {i+1}", x + 4.8, y + 2.26, 1.3, 0.33, sz=9, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)

footer(s, 12, TOTAL_SLIDES)

# ===================================================
# SLIDE 13 — DEMO LANGSUNG
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)

# Full-slide demo card
rect(s, 0, 0, 13.33, 7.5, C_BG_CARD)
rect(s, 0, 0, 13.33, 0.08, C_ACCENT1)
rect(s, 0, 7.42, 13.33, 0.08, C_ACCENT1)

txt(s, "🎮", 5.65, 1.2, 2, 1.5, sz=64, align=PP_ALIGN.CENTER)
txt(s, "LIVE DEMO", 2, 2.7, 9.33, 0.8, sz=44, bold=True, color=C_ACCENT1, align=PP_ALIGN.CENTER)
txt(s, "ZenBlade AR — Spatial Fruit Master", 2, 3.5, 9.33, 0.5, sz=18, color=C_TEXT, align=PP_ALIGN.CENTER, italic=True)

rect(s, 4, 4.2, 5.33, 0.04, C_ACCENT1)

demo_steps = [
    "1.  Jalankan ZenBlade AR dari shortcut Desktop",
    "2.  Python AR Bridge aktif → kamera webcam menyala",
    "3.  Angkat tangan di depan kamera → blade muncul mengikuti jari",
    "4.  Tebas buah START untuk memulai permainan",
    "5.  Mainkan! Tebas buah, hindari bom, raih combo tertinggi!",
]
for i, step in enumerate(demo_steps):
    txt(s, step, 3.5, 4.5 + i * 0.42, 6.33, 0.4, sz=13, color=C_TEXT, align=PP_ALIGN.CENTER)

txt(s, "⚡  Pastikan kamera laptop aktif dan pencahayaan cukup", 2, 6.8, 9.33, 0.4, sz=10, color=C_ACCENT2, align=PP_ALIGN.CENTER, italic=True)

footer(s, 13, TOTAL_SLIDES)

# ===================================================
# SLIDE 14 — TANTANGAN & SOLUSI (DETAIL)
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Tantangan & Solusi", "Hambatan Teknis Selama Pengembangan", num=12)

challenges = [
    ("MediaPipe Model Tidak Terbundel", 
     "Saat dikompilasi dengan PyInstaller, file model AI (.tflite) tidak ikut terbawa.\nAplikasi crash dengan error FileNotFoundError saat dijalankan di komputer lain.",
     "Membuat file .spec khusus yang memindai seluruh folder mediapipe secara rekursif\ndan menyertakan semua file data termasuk model .tflite ke dalam bundle exe.",
     C_RED, C_GREEN),
    ("Background Kamera Menutupi Objek Game",
     "Canvas ScreenSpaceOverlay selalu render DI ATAS semua objek 3D — buah dan trail\njadi tidak terlihat, hanya tampak background kamera saja.",
     "Mengganti Canvas dengan World-Space Quad di posisi Z=9 (di belakang buah Z=0,\nkamera Z=-10). Objek game tetap render di depan background kamera.",
     C_RED, C_GREEN),
    ("Launcher Tidak Menemukan File Game",
     "Saat shortcut di Desktop dijalankan sebagai Administrator, Windows mengalihkan\nworking directory ke C:\\Windows\\System32 — semua file path relatif gagal.",
     "Menambahkan perintah cd /d \"%~dp0\" di awal file .bat agar working directory\nselalu di-set ke folder dimana file .bat berada, apapun cara menjalankannya.",
     C_RED, C_GREEN),
    ("Trail Tangan Tidak Hilang & Terlalu Lebar",
     "Saat tangan keluar dari frame, trail lama tetap tampil di posisi terakhir.\nTrail juga terlalu lebar sehingga menutupi buah dan mengganggu visual.",
     "Menambahkan fungsi ClearAllTrails() yang dipanggil saat tangan keluar frame.\nLebar trail disesuaikan (0.6 unit) dan panjang ekor diperpanjang (1.5 detik).",
     C_RED, C_GREEN),
]

for i, (judul, masalah, solusi, c_prob, c_sol) in enumerate(challenges):
    y = 1.4 + i * 1.48
    # Masalah (kiri)
    rounded_rect(s, 0.3, y, 5.4, 1.32, RGBColor(0x2A,0x10,0x10))
    rect(s, 0.3, y, 0.07, 1.32, c_prob)
    txt(s, f"❌  {judul}", 0.5, y + 0.05, 5.0, 0.3, sz=10, bold=True, color=c_prob)
    txt(s, masalah, 0.5, y + 0.38, 5.0, 0.9, sz=8, color=C_TEXT)
    # Panah
    txt(s, "▶", 5.8, y + 0.35, 0.4, 0.5, sz=18, color=C_ACCENT2, align=PP_ALIGN.CENTER)
    # Solusi (kanan)
    rounded_rect(s, 6.4, y, 6.6, 1.32, RGBColor(0x0A,0x2A,0x10))
    rect(s, 6.4, y, 0.07, 1.32, c_sol)
    txt(s, "✅  Solusi", 6.6, y + 0.05, 6.2, 0.3, sz=10, bold=True, color=c_sol)
    txt(s, solusi, 6.6, y + 0.38, 6.2, 0.9, sz=8, color=C_TEXT)

footer(s, 14, TOTAL_SLIDES)

# ===================================================
# SLIDE 15 — PENGUJIAN
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Pengujian Sistem", "Hasil Pengujian Fungsional & Performa", num=13)

# Tabel pengujian fungsional
card(s, 0.3, 1.4, 12.7, 3.3, C_BLUE, C_BG_CARD)
txt(s, "📋  Pengujian Fungsional (Black Box Testing)", 0.55, 1.5, 12, 0.4, sz=13, bold=True, color=C_BLUE)
rect(s, 0.55, 1.9, 12.2, 0.02, RGBColor(0x33,0x33,0x44))

# Header tabel
cols_tabel = [("No.", 0.4), ("Skenario Pengujian", 3.5), ("Input", 2.5), ("Output yang Diharapkan", 3.0), ("Hasil", 2.2)]
hx = 0.55
for label, w in cols_tabel:
    rounded_rect(s, hx, 1.98, w, 0.35, C_BLUE)
    txt(s, label, hx + 0.05, 2.0, w - 0.1, 0.3, sz=9, bold=True, color=C_WHITE, align=PP_ALIGN.CENTER)
    hx += w + 0.08

# Baris data
data_tabel = [
    ("1", "Deteksi tangan oleh kamera", "Tangan di depan webcam", "21 landmark terdeteksi", "✅ Berhasil"),
    ("2", "Blade mengikuti jari", "Gerakkan jari telunjuk", "Blade mengikuti real-time", "✅ Berhasil"),
    ("3", "Tebas buah menambah skor", "Tebas buah semangka", "Skor +15, efek tebas", "✅ Berhasil"),
    ("4", "Bom mengakhiri game", "Sentuh bom", "Game over, efek ledakan", "✅ Berhasil"),
    ("5", "Installer bekerja di PC lain", "Jalankan Setup.exe", "Game terinstal & berjalan", "✅ Berhasil"),
]

for ri, row in enumerate(data_tabel):
    ry = 2.4 + ri * 0.36
    bg_r = C_BG_CARD2 if ri % 2 == 0 else C_BG_CARD
    hx = 0.55
    for ci, (label, w) in enumerate(cols_tabel):
        rounded_rect(s, hx, ry, w, 0.32, bg_r)
        c_val = C_GREEN if "✅" in row[ci] else C_TEXT
        txt(s, row[ci], hx + 0.05, ry + 0.02, w - 0.1, 0.28, sz=8, color=c_val, align=PP_ALIGN.CENTER)
        hx += w + 0.08

# Pengujian performa
card(s, 0.3, 4.9, 12.7, 2.2, C_ACCENT1, C_BG_CARD)
txt(s, "⚡  Pengujian Performa", 0.55, 5.0, 12, 0.4, sz=13, bold=True, color=C_ACCENT1)
rect(s, 0.55, 5.4, 12.2, 0.02, RGBColor(0x33,0x33,0x44))

perfs = [
    ("Latency Hand Tracking", "<50ms", "Gerakan tangan ke blade terasa responsif", C_GREEN),
    ("Frame Rate Game", "60 FPS", "Gameplay smooth tanpa stuttering di laptop standar", C_GREEN),
    ("Frame Rate Kamera", "30 FPS", "Video webcam background ditampilkan lancar", C_GREEN),
    ("Ukuran Installer", "~450 MB", "Cukup kecil untuk dibagikan via flashdisk/cloud", C_BLUE),
]

for i, (metric, value, note, color) in enumerate(perfs):
    x = 0.55 + i * 3.15
    rounded_rect(s, x, 5.5, 2.95, 1.4, C_BG_CARD2)
    txt(s, metric, x + 0.1, 5.55, 2.7, 0.3, sz=9, bold=True, color=C_TEXT)
    txt(s, value, x + 0.1, 5.85, 2.7, 0.4, sz=20, bold=True, color=color, align=PP_ALIGN.CENTER)
    txt(s, note, x + 0.1, 6.3, 2.7, 0.5, sz=8, color=C_TEXT_DIM, align=PP_ALIGN.CENTER)

footer(s, 15, TOTAL_SLIDES)

# ===================================================
# SLIDE 16 — KESIMPULAN & SARAN
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)
header(s, "Kesimpulan & Saran", "Ringkasan Hasil & Rekomendasi Pengembangan", num=14)

# Kesimpulan
card(s, 0.3, 1.4, 12.7, 3.1, C_GREEN, C_BG_CARD)
txt(s, "✅  Kesimpulan", 0.55, 1.5, 12, 0.4, sz=15, bold=True, color=C_GREEN)
rect(s, 0.55, 1.9, 12.2, 0.02, RGBColor(0x33,0x33,0x44))

kesimpulan = [
    ("🎯", "ZenBlade AR berhasil dibangun sebagai game Augmented Reality yang menggunakan gerakan tangan nyata pemain sebagai\ninput utama, tanpa memerlukan controller atau perangkat tambahan — cukup kamera laptop bawaan."),
    ("🤖", "Integrasi Python (MediaPipe AI) dengan Unity3D (Game Engine) melalui komunikasi TCP/IP Socket berhasil berjalan\nsecara real-time dengan latency <50ms, membuktikan arsitektur client-server yang efektif untuk aplikasi AR."),
    ("📦", "Seluruh sistem berhasil dikemas menjadi installer mandiri (.exe) yang dapat didistribusikan dan dijalankan\ndi komputer target tanpa perlu menginstal Python, Unity, atau dependency lainnya secara terpisah."),
    ("🎮", "Berbagai fitur visual mewah (trail api, slash splash, combo system, efek partikel) berhasil diimplementasikan\nuntuk meningkatkan pengalaman bermain dan daya tarik game sebagai media pembelajaran interaktif."),
]

for i, (icon, desc) in enumerate(kesimpulan):
    y = 1.98 + i * 0.65
    txt(s, icon, 0.55, y, 0.4, 0.3, sz=14)
    txt(s, desc, 0.95, y, 11.8, 0.6, sz=9, color=C_TEXT)

# Saran
card(s, 0.3, 4.7, 12.7, 2.5, C_ACCENT2, C_BG_CARD)
txt(s, "💡  Saran Pengembangan Lebih Lanjut", 0.55, 4.8, 12, 0.4, sz=15, bold=True, color=C_ACCENT2)
rect(s, 0.55, 5.2, 12.2, 0.02, RGBColor(0x33,0x33,0x44))

saran_data = [
    ("🌐", "Multiplayer Online", "Tambah mode multiplayer agar bisa bermain bersama via jaringan", C_BLUE),
    ("📱", "Port ke Mobile", "Adaptasi ke platform Android/iOS menggunakan AR Foundation", C_GREEN),
    ("📚", "Mode Edukasi", "Tambah mode tebak buah, kuis nutrisi, dan level pembelajaran", C_ACCENT1),
    ("☁️", "Cloud Leaderboard", "Implementasi papan skor online agar pemain bisa bersaing global", C_PURPLE),
]

for i, (icon, judul, desc, color) in enumerate(saran_data):
    x = 0.55 + i * 3.15
    rounded_rect(s, x, 5.3, 2.95, 1.7, C_BG_CARD2)
    circle(s, x + 1.0, 5.4, 0.5, color)
    txt(s, icon, x + 1.0, 5.42, 0.5, 0.45, sz=16, align=PP_ALIGN.CENTER)
    txt(s, judul, x + 0.1, 5.95, 2.7, 0.3, sz=10, bold=True, color=color, align=PP_ALIGN.CENTER)
    txt(s, desc, x + 0.1, 6.25, 2.7, 0.7, sz=8, color=C_TEXT, align=PP_ALIGN.CENTER)

footer(s, 16, TOTAL_SLIDES)

# ===================================================
# SLIDE 17 — PENUTUP (TERIMA KASIH)
# ===================================================
s = prs.slides.add_slide(BLANK)
bg(s, C_BG_DARK)

# Panel dekoratif kiri (sama seperti cover)
rect(s, 0, 0, 0.5, 7.5, C_FIRE_RED)
rect(s, 0.5, 0, 0.08, 7.5, C_ACCENT1)
rect(s, 0.58, 0, 0.04, 7.5, C_ACCENT2)
rect(s, 0.8, 0, 12.53, 7.5, C_BG_CARD)

rect(s, 1.5, 0.6, 10.5, 0.06, C_ACCENT1)

txt(s, "🙏", 5.5, 1.0, 2.33, 1.5, sz=60, align=PP_ALIGN.CENTER)
txt(s, "TERIMA KASIH", 1.5, 2.5, 10.5, 0.8, sz=42, bold=True, color=C_ACCENT1, align=PP_ALIGN.CENTER)

rect(s, 4, 3.35, 5.33, 0.06, C_ACCENT1)

txt(s, "Presentasi Proyek Pembuatan Aplikasi", 1.5, 3.6, 10.5, 0.5, sz=16, color=C_TEXT, align=PP_ALIGN.CENTER)
txt(s, "ZenBlade AR — Spatial Fruit Master", 1.5, 4.0, 10.5, 0.5, sz=18, bold=True, color=C_ACCENT2, align=PP_ALIGN.CENTER, italic=True)

# Anggota kelompok di penutup
rect(s, 3.5, 4.7, 6.33, 0.04, RGBColor(0x33,0x33,0x44))
txt(s, "ANGGOTA KELOMPOK", 3.5, 4.85, 6.33, 0.35, sz=11, bold=True, color=C_ACCENT2, align=PP_ALIGN.CENTER)

for i, (nama, nim) in enumerate(anggota):
    txt(s, f"{nama}  ({nim})", 3.5, 5.25 + i * 0.32, 6.33, 0.3, sz=11, color=C_TEXT, align=PP_ALIGN.CENTER)

rect(s, 3.5, 6.95, 6.33, 0.04, RGBColor(0x33,0x33,0x44))
txt(s, "Sesi Tanya Jawab   🎤", 3.5, 7.0, 6.33, 0.35, sz=13, bold=True, color=C_GOLD, align=PP_ALIGN.CENTER)

footer(s, 17, TOTAL_SLIDES)

# ===================================================
# SIMPAN FILE
# ===================================================
# Update total slide count in footers
TOTAL_SLIDES = len(prs.slides)

output_path = r"C:\ZenBladeAR\ZenBlade_AR_Presentasi_v2.pptx"
prs.save(output_path)
print(f"PPT berhasil dibuat: {output_path}")
print(f"Total slide: {TOTAL_SLIDES}")
print(f"Lokasi file: {output_path}")

