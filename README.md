# System Monitor

**English** · [Русский](README.ru.md)

[![Release](https://img.shields.io/github/v/release/BaZaWW/SYSTEM_monitor?label=release&color=3ddc97)](https://github.com/BaZaWW/SYSTEM_monitor/releases/latest)
![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-4dabf7)
![License](https://img.shields.io/badge/license-All%20rights%20reserved-lightgrey)

A lightweight Windows utility that shows CPU and GPU temperature, memory usage, CPU clock, disk, battery and the
processes that load your computer the most. Dark UI, tray icon, and an always-on-top mini window.
No installation needed: unzip and run. The interface is available in **English and Russian**.

**[⬇ Download SystemMonitor.zip](https://github.com/BaZaWW/SYSTEM_monitor/releases/latest/download/SystemMonitor.zip)** · [All releases](https://github.com/BaZaWW/SYSTEM_monitor/releases)

![Main window](docs/screenshots/en/main.png)

<sub>The values in the screenshots are sample data: they only show how the interface looks.</sub>

## Quick start

1. **Download** the archive using the link above and unzip it to any folder.
2. **Once**, run `Install_driver.bat`. It installs the PawnIO driver, which is required to read CPU temperature.
   Rebooting afterwards is recommended.
3. **Run** `SystemMonitor.exe` and confirm the administrator prompt.

> Requirements: Windows 10 or 11. Nothing else to install (.NET Framework 4.7.2 is part of Windows).

## Features

Every card can be turned on or off in the settings (the button in the top-right corner). Your choice is remembered.

| Card | What it shows | Default |
|---|---|:---:|
| CPU | temperature | on |
| Memory | used memory, percent and GB | on |
| Clock and power | CPU clock (GHz) and power (W) | on |
| Disk | temperature and used space | on |
| Top 5 processes | what loads the CPU or memory the most | on |
| GPU | temperature and load | off |
| Fan | speed (RPM) | off |
| Battery | charge and state: charging, on battery, time left | off |

**Tray icon.** The icon shows the CPU temperature. Hover over it to see a tooltip with CPU, GPU (if readable), memory
and clock. Minimizing the window sends the app to the tray.

**Mini window.** A small always-on-top plate with CPU and GPU temperature and memory usage. Turn it on in the settings or
from the tray menu. Drag it anywhere, its position is remembered. Double-click opens the main window, right-click opens
a menu.

**Languages.** English and Russian. By default the language follows Windows; change it in the settings
(Language: Auto, English, Русский).

**Economy mode.** While the window is minimized to the tray, the app reads only the CPU and memory and runs at a lower
priority. Disk and the process list are polled less often.

## Screenshots

| Settings | Top processes | Mini window |
|:---:|:---:|:---:|
| <img src="docs/screenshots/en/settings.png" width="260"> | <img src="docs/screenshots/en/processes-memory.png" width="260"> | <img src="docs/screenshots/en/mini-window.png" width="260"> |

## FAQ

<details>
<summary><b>CPU temperature shows 0 °C or a dash</b></summary>

AMD processors need the PawnIO driver. Run `Install_driver.bat` (it installs the driver via winget), reboot, and start
the app again. If winget is not available, download the installer manually:
https://github.com/namazso/PawnIO.Setup/releases/latest
</details>

<details>
<summary><b>Why does it need administrator rights?</b></summary>

Temperatures and other readings are read through a driver, and access to it requires administrator rights.
Without them the sensors do not work.
</details>

<details>
<summary><b>Windows SmartScreen warns about an unknown app</b></summary>

The file is not signed with a paid code-signing certificate, so Windows is cautious. Click "More info", then "Run anyway".
</details>

<details>
<summary><b>No GPU or fan readings</b></summary>

Available sensors depend on your hardware. Integrated graphics often have no temperature sensor, and laptops usually do
not expose fan speed. Such cards will show a dash or "No data". The GPU is polled only while its card or the mini window
is enabled.
</details>

<details>
<summary><b>Where are the settings stored, and how do I uninstall?</b></summary>

Settings are stored in `%APPDATA%\SystemMonitor\settings.ini`. To uninstall, close the app and delete its folder and
(optionally) the settings folder. The PawnIO driver is installed separately and can be removed from the list of installed
apps in Windows.
</details>

<details>
<summary><b>How much does it use?</b></summary>

The app is designed to run in the background all day: animation runs only while something is moving, disk and the
process list are polled rarely, and the tray mode reads the bare minimum. Task Manager will show the exact load on your
machine.
</details>

## For developers

<details>
<summary>Building from source</summary>

The source code is published for viewing only; any other use requires the author's written permission
(see [License](#license)). Building needs only Windows (`csc.exe` ships with .NET Framework) and internet access:

```bat
git clone https://github.com/BaZaWW/SYSTEM_monitor.git
cd SYSTEM_monitor
build.bat
```

The script downloads LibreHardwareMonitor v0.9.6, compiles `src/App.cs` and produces `dist\SystemMonitor.zip`.

**Automated releases.** The repository has a GitHub Actions workflow: after `git tag v1.1.1` and
`git push origin v1.1.1` the build runs on GitHub and the archive appears under Releases.
</details>

## License

All rights reserved. The source code is published for viewing only: you may not use, copy, modify or distribute it
without the author's written permission. The compiled application from Releases may be used free of charge for
personal, non-commercial purposes. See [LICENSE](LICENSE). Third-party components remain under their own licenses
([THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)).

## Credits

Sensor data is read with [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) (MPL-2.0).
