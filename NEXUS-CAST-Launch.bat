@echo off
setlocal
cd /d "%~dp0"

REM Make UxPlay and its MSYS2/GStreamer DLLs discoverable.
if exist "C:\msys64\ucrt64\bin" set "PATH=C:\msys64\ucrt64\bin;%PATH%"

set "APP=%~dp0src\NexusCast.App\bin\Release\net10.0-windows\NexusCast.exe"

if not exist "%APP%" (
    echo NEXUS CAST chua duoc build. Dang build lan dau...
    where dotnet >nul 2>&1
    if errorlevel 1 (
        echo.
        echo Khong tim thay .NET SDK. Hay cai .NET 10 SDK roi thu lai.
        pause
        exit /b 1
    )
    dotnet build "%~dp0NexusCast.sln" -c Release
    if errorlevel 1 (
        echo.
        echo Build that bai. Kiem tra loi phia tren.
        pause
        exit /b 1
    )
)

if exist "%APP%" (
    start "" "%APP%"
    exit /b 0
)

REM Fallback for environments where the apphost EXE was not generated.
echo Khong tim thay apphost EXE, dang thu chay qua dotnet run...
start "NEXUS CAST" dotnet run --project "%~dp0src\NexusCast.App\NexusCast.App.csproj" -c Release
exit /b 0
