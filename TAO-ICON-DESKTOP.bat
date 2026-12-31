@echo off
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Tao-Shortcut-Desktop.ps1"
if errorlevel 1 (
    echo.
    echo Khong tao duoc shortcut. Hay gui anh loi cho minh.
    pause
    exit /b 1
)
echo.
echo Da tao icon NEXUS CAST tren Desktop!
echo Tu gio chi can bam dup icon NEXUS CAST de mo app.
timeout /t 4 >nul
