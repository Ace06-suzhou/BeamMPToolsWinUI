# BeamMPTools

<img width="512" height="512" alt="BeamMPTools logo" src="https://github.com/Ace06-suzhou/BeamMPToolsWinUI/blob/master/src/LOGO/logo.png" />

CN ver: [READMEZHCN.md](https://github.com/Ace06-suzhou/BeamMPToolsWinUI/blob/master/READMEZHCN.md)

**A lightweight Windows toolkit for BeamNG.drive and BeamMP.**

BeamMPTools is a Windows desktop utility that simplifies BeamNG.drive and BeamMP environment detection, BeamMP Launcher installation and updates, mod-package preparation, and game launching.

Built with **C# and WinUI 3**, BeamMPTools uses the native Windows Fluent Design System and follows the system's light and dark appearance settings.

## Features

- **Automatic Environment Detection**
  - Detect installed BeamNG.drive installations.
  - Locate existing BeamMP Launcher installations.
  - Identify the relevant game, launcher, and user-data directories.

- **BeamMP Launcher Installation and Updates**
  - Install or update the BeamMP Launcher.
  - Choose the default installation location or select a custom folder.
  - Reuse the detected Launcher location when appropriate.
  - Download and validate Launcher files before installation.
  - Optionally pre-download the BeamMP game mod package as part of the Launcher installation/update workflow.

- **BeamNG User Folder Detection**
  - Resolve the BeamNG user folder using the configuration locations also used by BeamMP Launcher.
  - Check the BeamNG installation's `startup.ini`, then `%LOCALAPPDATA%\BeamNG\BeamNG.drive.ini`, before falling back to the default user-folder location.
  - Support user folders on other drives.
  - Allow manual folder selection if automatic detection does not find the folder actually used by the game.
  - Save a manually selected location in `%LOCALAPPDATA%\BeamMPTools\settings.json`.
  - Install the mod package to `current\mods\multiplayer\beammp.zip` under the selected/resolved BeamNG user folder.

- **BeamMP Mod Package Pre-download**
  - Download the latest public `BeamMP.zip` asset from the official BeamMP GitHub Releases.
  - Verify the downloaded asset against the SHA-256 digest published for that Release before replacing the local file.
  - Download to a temporary file and only replace the existing package after validation succeeds.
  - Keep the Launcher’s own version and backend checks intact.

- **Steam Integration**
  - Launch BeamNG.drive through Steam.
  - Launch BeamMP while retaining Steam-based BeamNG.drive playtime tracking.

- **Path Management**
  - Automatically detect relevant installation paths.
  - Manually select a BeamMP Launcher installation directory if automatic detection fails.
  - Manually select the BeamNG user folder when necessary.

- **Logging**
  - Display application activities and operation results.
  - Provide error information to help troubleshoot failed operations.

- **Native Windows Interface**
  - Built with WinUI 3.
  - Uses Fluent Design controls.
  - Follows Windows light and dark mode settings.

## Screenshots

<img width="1426" height="752" alt="BeamMPTools screenshot" src="https://github.com/user-attachments/assets/5c477304-cac7-4425-87df-37650018f56f" />

## Requirements

- Windows 10 / Windows 11 (subject to the minimum Windows version supported by the current build).
- Steam installed for Steam-based game launching and playtime tracking.
- BeamNG.drive installed through Steam for the intended Steam integration.
- An internet connection to install/update BeamMP Launcher and, optionally, download the BeamMP game mod package.

## Usage

### 1. Environment Detection

Start BeamMPTools.

The application scans for installed BeamNG.drive and BeamMP Launcher locations. If the Launcher installation cannot be detected, you can specify its folder manually.

### 2. Install or Update BeamMP

Select **Install / Update BeamMP**, then choose where to install the Launcher:

- **Default Location** — Uses the detected Launcher directory when available, or the default directory for a new installation.
- **Custom Location** — Opens the Windows folder picker so you can choose another directory.

Review the selected location and confirm the operation.

### 3. Pre-download the BeamMP Game Mod

The **pre-download BeamMP game mod** option is enabled by default. When enabled, BeamMPTools downloads the latest public `BeamMP.zip` Release asset and verifies it against the SHA-256 digest published by GitHub. After validation, the package is installed at:

```text
<BeamNG user folder>\current\mods\multiplayer\beammp.zip
```

BeamMPTools resolves the BeamNG user-folder location from the game's `startup.ini`, the `%LOCALAPPDATA%\BeamNG\BeamNG.drive.ini` configuration, or the default location. If the detected location is not the one used by your game, select the correct user folder manually. You may select either the user-folder base directory or its `current` subfolder. The selected location is saved locally in `%LOCALAPPDATA%\BeamMPTools\settings.json`.

**Important:** GitHub Release SHA-256 verification confirms that the downloaded file matches the published Release asset. BeamMP Launcher performs its own check against the current mod build hash provided by the BeamMP backend. If the Release asset does not match the backend's current build, the Launcher may download or update the mod package again when it starts. Pre-downloading therefore does not guarantee that the Launcher will skip its own update check.

Close BeamNG.drive and BeamMP Launcher before replacing the mod package. If either application is running, the installation may be blocked until it is closed.

### 4. Launch BeamNG.drive

Select **Launch BeamNG** to start the game through Steam. Steam can then track BeamNG.drive playtime normally.

### 5. Launch BeamMP

Select **Launch BeamMP** to initialize BeamMP Launcher and start BeamNG.drive through the Steam-integrated workflow, allowing Steam to track BeamNG.drive playtime while you play BeamMP.

## Building from Source

### Development Environment

- Visual Studio with WinUI 3 development support.
- The .NET SDK matching the project's target framework.
- The Windows SDK required by the project.
- Windows App SDK.

### Build Steps

1. Clone or download this repository.
2. Open `BeamMPTools.sln` in Visual Studio.
3. Restore NuGet packages.
4. Set `BeamMPTools.App` as the startup project.
5. Select the appropriate platform configuration, such as `x64`.
6. Build and run the solution.

## Project Structure

```text
BeamMPTools/
├── src/
│   ├── BeamMPTools.App/
│   │   ├── Views/
│   │   ├── ViewModels/
│   │   └── Assets/
│   └── BeamMPTools.Core/
│       ├── Configuration/
│       ├── Detection/
│       ├── Installation/
│       ├── Launching/
│       ├── Logging/
│       └── Models/
├── BeamMPTools.sln
└── README.md
```

- **BeamMPTools.App** — WinUI 3 application, user interface, and MVVM presentation logic.
- **BeamMPTools.Core** — Core functionality, including environment detection, installation, launching, and logging.

## Troubleshooting

1. Make sure BeamNG.drive and Steam are installed correctly.
2. Verify the BeamMP Launcher installation directory. If necessary, select it manually.
3. Check the BeamNG user-folder path shown in BeamMPTools. If it differs from the folder used by the game, select the correct folder manually.
4. Close both BeamNG.drive and BeamMP Launcher before installing or replacing `beammp.zip`.
5. If BeamMP Launcher downloads the mod package again after pre-download, its backend build hash may differ from the GitHub Release asset. This is part of the Launcher's own update check.
6. Check the application log for error details.
7. When reporting an issue, include the relevant log output and steps to reproduce it.

## Contributing

Bug reports, feature suggestions, and code contributions are welcome. Please provide clear reproduction steps when reporting bugs.

## License

See `LICENSE.txt` for licensing terms.

## Disclaimer

BeamMPTools is an independent, community-developed utility. It is not an official product of BeamMP, BeamNG GmbH, or Valve Corporation.

BeamNG.drive, BeamMP, and Steam are trademarks or product names of their respective owners.
