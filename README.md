# NEXUS CAST 0.1

Windows WPF front-end prototype for the UxPlay AirPlay receiver.

## Requirements

- Windows 10/11 x64
- .NET 10 SDK
- Visual Studio 2022 (for .NET 10, use VS 2026; alternatively build from CLI with .NET 10 SDK)
- UxPlay built for Windows using MSYS2 UCRT64

## Build UxPlay (official upstream method)

Install MSYS2 from https://www.msys2.org/ and open the **MSYS2 UCRT64** terminal.

Update package database (if prompted to close terminal, reopen UCRT64 and repeat):
```bash
pacman -Syu
```

Install toolchain and dependencies:
```bash
pacman -S --needed mingw-w64-ucrt-x86_64-gcc mingw-w64-ucrt-x86_64-cmake mingw-w64-ucrt-x86_64-ninja mingw-w64-ucrt-x86_64-libplist mingw-w64-ucrt-x86_64-gstreamer mingw-w64-ucrt-x86_64-gst-plugins-base mingw-w64-ucrt-x86_64-gst-plugins-good mingw-w64-ucrt-x86_64-gst-plugins-bad mingw-w64-ucrt-x86_64-gst-libav mingw-w64-ucrt-x86_64-openssl mingw-w64-ucrt-x86_64-pkgconf git
```

Clone and build:
```bash
cd /c/
git clone https://github.com/FDH2/UxPlay.git
cd UxPlay
mkdir -p build
cd build
cmake -G Ninja ..
ninja
```

The executable should be in `UxPlay/build/uxplay.exe`. UxPlay 1.74+ has an internal mDNS implementation, so Bonjour SDK is not required for the default build. If building an older release, follow that release's README.

Install the runtime GStreamer plugin packages if they are not already present:
```bash
pacman -S --needed mingw-w64-ucrt-x86_64-gst-plugins-good mingw-w64-ucrt-x86_64-gst-plugins-bad mingw-w64-ucrt-x86_64-gst-libav
```

Keep the MSYS2 UCRT64 `bin` folder on PATH while testing:
`C:\msys64\ucrt64\bin`

## Build NEXUS CAST

From PowerShell in this folder:
```powershell
dotnet --info
dotnet restore .\NexusCast.sln
dotnet build .\NexusCast.sln -c Release
dotnet run --project .\src\NexusCast.App\NexusCast.App.csproj
```

If Visual Studio 2022 cannot target net10.0, update Visual Studio or use the .NET 10 CLI. Microsoft's current compatibility table lists Visual Studio 2026 for .NET 10; Visual Studio 2022 supports .NET 9 with version 17.12+.

## First run

1. Launch NEXUS CAST.
2. Browse to `uxplay.exe`.
3. Keep the UxPlay runtime DLLs/plugins available (for first test, add `C:\msys64\ucrt64\bin` to the Windows PATH before launching).
4. Save Configuration.
5. Click Start Receiver.
6. Ensure iPad and PC are on the same Wi-Fi/LAN and not isolated by guest Wi-Fi.
7. Open iPad Control Center > Screen Mirroring > select `NEXUS CAST`.

## Important prototype limitations

- This prototype launches UxPlay as a separate process and captures its stdout/stderr.
- UxPlay's own GStreamer pipeline handles rendering and audio output. This version does not yet embed the video output inside the WPF window, nor does it yet expose a selectable WASAPI audio device.
- The dashboard's connection indicator currently means "UxPlay process running / advertising", not confirmed iPad session connected. The log is the source for receiver diagnostics.
- UxPlay is GPLv3. Review its license and distribution obligations before bundling it with a closed-source installer.
- UxPlay command-line options and build dependencies can change; refer to the upstream README: https://github.com/FDH2/UxPlay

## USB-C wired discovery prototype (current update)

The dashboard now includes **Detect iPad**, which performs a best-effort query of Windows Plug-and-Play devices for Apple/iPad/iPhone USB entries. This is only a device-presence check. It does not establish a USB data tunnel and does not mean that screen mirroring is connected.

For real USB-C screen streaming, a separate iPad app with a ReplayKit Broadcast Upload Extension is required, along with an iPad-to-Windows USB transport, H.264 encoding/decoding, and a WPF video renderer. See `ios-companion/README.md` for the implementation plan. The iOS component must be built and signed using Xcode on macOS and tested on a physical iPad.

The current build therefore keeps UxPlay/AirPlay as the only working mirroring engine; the new USB section is explicitly labelled as discovery-only to avoid reporting a false streaming connection.
