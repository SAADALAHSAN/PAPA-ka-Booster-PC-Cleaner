# ⚡ PAPA ka Booster — 3D Pro Edition (v3.2)

**PAPA ka Booster** is a standalone, lightweight 64-bit Windows optimization console, deep storage/browser/app cleaner, kernel latency tuner, and live FPS HUD built in pure C# & WPF DirectX `Viewport3D` with zero third-party runtime dependencies.

## ⬇️ Download (Windows 10 / 11 x64)

- **Portable Package (`.zip`):** [Download PAPA-ka-Booster-v3.2.0-win-x64.zip](https://github.com/SAADALAHSAN/PAPA-ka-Booster-PC-Cleaner/releases/latest/download/PAPA-ka-Booster-v3.2.0-win-x64.zip) *(recommended — includes `PAPA ka Booster.exe`, `icon.ico`, and `README.md`)*
- **Standalone Executable (`.exe`):** [Download PAPA-ka-Booster-v3.2.0-x64.exe](https://github.com/SAADALAHSAN/PAPA-ka-Booster-PC-Cleaner/releases/latest/download/PAPA-ka-Booster-v3.2.0-x64.exe)
- **All Releases & Checksums:** [GitHub Releases](https://github.com/SAADALAHSAN/PAPA-ka-Booster-PC-Cleaner/releases)

> **Quick Start:** Download and extract the `.zip` (or run the `.exe` directly) → approve the UAC prompt (`KERNEL ADMIN`) → click **Boost System** (`Ctrl+Shift+B`), configure **Deep Clean** (Browser & Windows App Caches), or toggle **`[◈ HUD]`** for the live FPS overlay.

---

## ✨ Key Features

### 1. 🌌 Hardware-Accelerated 3D UI & Floating Live FPS HUD
- **DirectX `Viewport3D` Quantum Reactor:** Faceted 3D plasma crystal with counter-rotating machined gyro rings whose spin and glow respond dynamically to live memory load and boost cycles (automatically pauses rendering when minimized to tray for **0% idle GPU/CPU usage**).
- **Floating Always-on-Top Mini HUD (`[◈ HUD]`):** Draggable smoked-glass overlay pill displaying:
  - **Live FPS Meter:** Real-time frame rate via zero-injection kernel ETW (`Microsoft-Windows-DXGI` & `Microsoft-Windows-DxgKrnl` Present telemetry) with automatic foreground/game tracking and color-coded thresholds (`>= 55` green, `30–54` white, `< 30` red).
  - **Live System Telemetry:** `RAM %`, `CPU %`, `Kernel Timer ms`, and active process count, plus a 1-click **`⚡` Boost** trigger.
- **4-Tab Command Deck:** `Performance`, `Deep Clean`, `Automation`, and `Diagnostics` with live RAM/CPU sparklines and event console logging.

### 2. 🧠 Kernel Memory & Standby Engine
- **Process Working Sets:** Trims idle memory pages across running processes (`EmptyWorkingSet`).
- **System File Cache:** Flushes Windows NT file cache working set (`SetSystemFileCacheSize`).
- **Standby & Modified Page Lists:** Purges Standby Page List, Low-Priority Standby List, flushes Modified Page List, and runs Physical Memory Page Combining via `NtSetSystemInformation`.

### 3. 🧹 Deep Storage, Browser & Windows App Cleaner
Every target can be toggled individually under **Deep Clean**:
- **Browser Cache Cleaner (All Profiles):** Cleans regenerable `Cache`, `Code Cache`, `GPUCache`, `DawnWebGPUCache`, `DawnGraphiteCache`, `Service Worker` cache, `Media Cache`, `ShaderCache`, `GrShaderCache`, and `Crashpad\reports` across:
  - **Chromium browsers:** Brave (Release/Beta/Nightly), Google Chrome (Release/Beta/Canary), Microsoft Edge (Release/Beta), Chromium, Vivaldi, Opera & Opera GX.
  - **Gecko browsers:** Firefox, LibreWolf, Waterfox, Zen (`cache2`, `startupCache`, `shader-cache`, `jumpListCache`, `thumbnails`).
  - *Safe by design:* Preserves bookmarks, saved passwords/logins, cookies, browsing history, extensions, and `Local Storage`; skips directory junctions/reparse points.
- **Windows & Desktop App Caches:**
  - **Microsoft Store / UWP Windows Apps (`%LOCALAPPDATA%\Packages\*`):** Cleans `TempState`, `AC\Temp`, `AC\INetCache`, `LocalCache\Temp`, `LocalCache\Local\Microsoft\Windows\INetCache`, and WebView2 `LocalState\EBWebView` caches (without touching app settings or `INetCookies`).
  - **Windows System Web & RDP Caches:** `Microsoft\Windows\INetCache`, `WebCache`, and `Terminal Server Client\Cache`.
  - **Desktop / Electron / WebView2 Apps:** Steam (`htmlcache`), Spotify (`Browser` cache), Teams, VS Code, and user app `Cache`, `Code Cache`, `GPUCache`, `CachedData`, and `EBWebView` caches.
- **OS, GPU & Network Junk Targets:**
  - Windows Recycle Bin (`SHEmptyRecycleBin`)
  - User `%TEMP%` and `C:\Windows\Temp`
  - Windows `Prefetch`
  - DirectX & GPU Shader Cache (`D3DSCache`, `DXCache`, NVIDIA/AMD `DXCache`)
  - Windows `CrashDumps`, WER reports, Windows Update `SoftwareDistribution\Download`, and DNS Resolver Flush (`DnsFlushResolverCache`).

### 4. ⚡ Latency, Power, Gaming & Process Control
- **0.5ms Kernel Timer Resolution Lock:** Locks Windows timer resolution down to `0.50ms` via `NtSetTimerResolution` to reduce input delay and frame-time jitter.
- **High-Frequency Power Scheme Switcher:** Activates `GameTurbo`, `Atlas Power Scheme`, `Dynamic Boost Performance`, `Ultimate Performance`, or `High Performance` via `powrprof.dll` (`PowerSetActiveScheme`).
- **Foreground Game CPU Priority:** Elevates known games & emulators (`HD-Player` / BlueStacks, `BloodStrike`, `Brawlhalla`, `LDPlayer`, `Valorant`, `CS2`, `GTA5`, `Fortnite`, `Minecraft`, `GenshinImpact`, `Roblox`, etc.) to `High` priority while lowering background browser/sync hogs to `BelowNormal`.
- **Disable Nagle Packet Buffering:** Applies `TCPNoDelay=1` & `TcpAckFrequency=1` on active NICs.
- **Live Process Suspension (`NtSuspendProcess` / `NtResumeProcess`):** Freeze heavy background processes to `0%` CPU without closing windows, and thaw individually or via **Resume All** (also auto-resumes on exit).
- **64GB SvcHost Consolidation & Service Trimmer:** Groups split Windows `svchost.exe` instances (`SvcHostSplitThresholdInKB = 67108864`) and stops `SysMain` / `WSearch` or trims idle background bloatware.

### 5. ⌨️ Automation, Hotkeys & CLI Modes
- **Autonomous Daemon:** Configurable periodic auto-clean (`1m`–`60m`) and RAM pressure trigger (`65%`–`90%`).
- **Global In-Game Hotkey:** Trigger full optimization anytime using `Ctrl+Shift+B`, `Ctrl+Alt+B`, `F9`, or `F10` with optional two-tone acoustic chime.
- **Single-Instance System Tray:** Minimizes cleanly to the notification area with live RAM/CPU/Process tooltip and optional Windows sign-in autostart (`/tray`).
- **CLI Flags:**
  - `/tray` or `-tray` — Start minimized in the system tray
  - `/clean` or `-clean` — Run full system optimization from console
  - `/junk` — Run Storage, Browser & App Cache purge only
  - `/trim` — Run Process & Service Trimmer only

---

## 🛠 Build from Source

No Visual Studio or external packages required — compiles directly using the built-in Windows `.NET Framework 4.x` (`v4.0.30319`) x64 compiler:

```bat
build.bat
```

Or run directly from PowerShell / Command Prompt:

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /platform:x64 /lib:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF" /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /r:System.Xaml.dll /r:System.ServiceProcess.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /win32manifest:app.manifest /win32icon:icon.ico /out:"PAPA ka Booster.exe" NativeEngines.cs Controls3D.cs MiniHudWindow.cs PapaKaBooster.cs
```

---

## 📁 Project Structure

| File | Description |
|---|---|
| `PAPA ka Booster.exe` | Standalone 64-bit compiled Windows executable (v3.2) |
| `PapaKaBooster.cs` | Main 3D Command Deck UI, 4-tab layout, hotkey & tray lifecycle, CLI entry point |
| `NativeEngines.cs` | NT Kernel memory manager, ETW `FpsMonitor`, hardware/timer/TCP optimizer, process freezer & browser/app junk cleaner |
| `Controls3D.cs` | DirectX `Viewport3D` Quantum Reactor, 3D mechanical buttons, toggle switches, steppers & design system |
| `MiniHudWindow.cs` | Always-on-top floating 3D Cyber-Pill HUD overlay with live FPS meter |
| `app.manifest` | Per-monitor DPI awareness & UAC `requireAdministrator` manifest |
| `build.bat` | One-click `.NET Framework 4.8` x64 build script |
| `icon.ico` | Application & tray icon |

---

## ⚙️ Requirements & Notes
- **OS:** Windows 10 / Windows 11 (64-bit)
- **Runtime:** `.NET Framework 4.8` (pre-installed on Windows 10/11)
- **Privileges:** Administrator (`KERNEL ADMIN`) requested via `app.manifest` for NT memory list purging, `0.5ms` timer resolution, `SvcHost` registry consolidation, TCP `NoDelay`, and ETW FPS telemetry.
- **Settings Path:** `%APPDATA%\PAPAkaBooster\config.ini`
