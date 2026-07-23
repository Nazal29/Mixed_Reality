# 1. Kompres seluruh folder Release menjadi file game.zip
Write-Host "=== [1/3] Mengompres folder Release menjadi game.zip... ==="
if (Test-Path "game.zip") { Remove-Item "game.zip" }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory("C:\ZenBladeAR\Release", "C:\ZenBladeAR\game.zip")

# 2. Cari compiler C# bawaan Windows (csc.exe)
Write-Host "=== [2/3] Mencari Compiler C# bawaan Windows... ==="
$cscPath = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $cscPath)) {
    $cscPath = "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
}

if (-not (Test-Path $cscPath)) {
    Write-Error "Compiler C# (csc.exe) tidak ditemukan! Pastikan .NET Framework v4.0 terpasang."
    exit
}

# 3. Compile Setup.cs dengan game.zip sebagai resource tertanam
Write-Host "=== [3/3] Mengompilasi Installer Setup.exe... ==="
$compileCmd = "& '$cscPath' /target:winexe /out:ZenBladeAR_Setup.exe /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /resource:game.zip Setup.cs"
Invoke-Expression $compileCmd

# 4. Bersihkan file sampah temporer
Write-Host "=== Membersihkan file temporer... ==="
if (Test-Path "game.zip") { Remove-Item "game.zip" }

if (Test-Path "ZenBladeAR_Setup.exe") {
    Write-Host "=============================================" -ForegroundColor Green
    Write-Host "SUKSES! ZenBladeAR_Setup.exe berhasil dibuat!" -ForegroundColor Green
    Write-Host "=============================================" -ForegroundColor Green
} else {
    Write-Error "Gagal mengompilasi installer!"
}
