@echo off
cd /d "%~dp0"
title ZenBlade AR Launcher

echo ===================================================
echo   ZENBLADE AR: SPATIAL FRUIT MASTER LAUNCHER
echo ===================================================
echo.
echo [1/2] Menjalankan Python MediaPipe AR Bridge...
start "" /b python ar_bridge.py
timeout /t 2 > nul

echo [2/2] Menjalankan Game Unity (ZenBladeAR)...
if exist "Build\ZenBladeAR.exe" (
    start "" "Build\ZenBladeAR.exe"
) else (
    echo.
    echo ERROR: File "Build\ZenBladeAR.exe" tidak ditemukan!
    echo Silakan lakukan Build di Unity terlebih dahulu ke folder "Build"
    echo dengan nama file "ZenBladeAR.exe".
    echo.
    pause
)
