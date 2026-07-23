# ZenBlade AR - ar_bridge.spec
# PyInstaller spec dengan MediaPipe data files yang lengkap

import os
import mediapipe as mp

# Path ke folder mediapipe
mediapipe_path = os.path.dirname(mp.__file__)

# Kumpulkan SEMUA file data dari mediapipe (model .tflite, dll)
mediapipe_datas = []
for root, dirs, files in os.walk(mediapipe_path):
    for f in files:
        full_path = os.path.join(root, f)
        # Path relatif dari site-packages/mediapipe
        rel_path = os.path.relpath(full_path, os.path.dirname(mediapipe_path))
        dest_dir = os.path.dirname(rel_path)
        mediapipe_datas.append((full_path, dest_dir))

a = Analysis(
    ['ar_bridge.py'],
    pathex=[],
    binaries=[],
    datas=mediapipe_datas,  # Sertakan SEMUA file mediapipe termasuk model .tflite
    hiddenimports=[
        'mediapipe',
        'mediapipe.python',
        'mediapipe.python.solutions',
        'mediapipe.python.solutions.hands',
        'mediapipe.python.solutions.drawing_utils',
        'mediapipe.python.solutions.drawing_styles',
        'cv2',
        'numpy',
    ],
    hookspath=[],
    runtime_hooks=[],
    excludes=[],
    win_no_prefer_redirects=False,
    win_private_assemblies=False,
    cipher=None,
    noarchive=False,
)

pyz = PYZ(a.pure, a.zipped_data, cipher=None)

exe = EXE(
    pyz,
    a.scripts,
    [],
    exclude_binaries=True,
    name='ar_bridge',
    debug=False,
    bootloader_ignore_signals=False,
    strip=False,
    upx=False,
    console=True,
)

coll = COLLECT(
    exe,
    a.binaries,
    a.zipfiles,
    a.datas,
    strip=False,
    upx=False,
    upx_exclude=[],
    name='ar_bridge',
)
