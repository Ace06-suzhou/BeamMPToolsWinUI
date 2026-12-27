# BeamMPTools
<img width="512" height="512" alt="app" src="https://github.com/Ace06-suzhou/BeamMPToolsWinUI/blob/master/src/LOGO/logo.png" />
CN ver :[READMEZHCN.md](https://github.com/Ace06-suzhou/BeamMPToolsWinUI/blob/master/READMEZHCN.md)

**A lightweight Windows toolkit for BeamNG.drive and BeamMP.**

BeamMPTools is a Windows desktop utility designed to simplify BeamNG.drive and BeamMP environment detection, launcher installation, updates, and game launching.

Built with **C# and WinUI 3**, BeamMPTools uses the native Windows Fluent Design System and supports the system's light and dark appearance modes.

## Features

- **Automatic Environment Detection**
  - Detect installed BeamNG.drive installations.
  - Locate existing BeamMP Launcher installations.
  - Identify relevant game and launcher directories.

- **BeamMP Launcher Installation and Updates**
  - Install or update the BeamMP Launcher.
  - Choose between the default installation directory and a custom location.
  - Automatically use the detected installation directory when appropriate.
  - Download and validate launcher files before installation.
  - Optionally download the official BeamMP game mod package alongside the Launcher.
  - Validate `BeamMP.zip` against the SHA-256 digest published with the official GitHub Release before replacing the installed file.

- **BeamNG User Folder Detection**
  - Resolve the active BeamNG user-folder location using the same configuration sources as BeamMP Launcher.
  - Check the game's `startup.ini`, then `BeamNG.drive.ini`, before falling back to the default profile location.
  - Support custom folders on other drives and manual folder selection.
  - Save a manually selected user-folder path in `%LOCALAPPDATA%\BeamMPTools\settings.json`.
  - Install the mod package into `current\mods\multiplayer\beammp.zip`.

- **Steam Integration**
  - Launch BeamNG.drive through Steam.
  - Launch BeamMP with Steam integration.
  - Allow Steam to track BeamNG.drive playtime.

- **Path Management**
  - Automatically detect installation paths.
  - Manually specify a BeamMP installation directory when automatic detection fails.

- **Logging**
  - Display application activities and operation results.
  - Provide error information for troubleshooting.

- **Native Windows Interface**
  - Built with WinUI 3.
  - Uses Fluent Design controls.
  - Follows Windows light and dark mode settings.

## Screenshots
<img width="1426" height="752" alt="app" src="https://github.com/user-attachments/assets/5c477304-cac7-4425-87df-37650018f56f" />





## Requirements

- Windows 10 / Windows 11 (depending on the minimum version supported by the application build).
- Steam installed for Steam-based game launching and playtime tracking.
- BeamNG.drive installed through Steam for the intended Steam integration.
- Internet connection for downloading or updating BeamMP Launcher and the optional BeamMP game mod package.

## Usage

### 1. Environment Detection

Launch BeamMPTools.

The application will scan the system for existing BeamNG.drive and BeamMP installations.

If an installation cannot be detected automatically, you can manually specify the BeamMP installation directory.

### 2. Install or Update BeamMP

Select **Install / Update BeamMP**.

You will be prompted to choose an installation location:

- **Default Location** — Uses the detected installation directory when available, or the default BeamMP Launcher directory for a new installation.
- **Custom Location** — Opens the Windows folder picker so you can select your preferred installation directory.

Review the selected directory and confirm the operation.

The **Install / Update BeamMP game mod** option is enabled by default. When selected, BeamMPTools also downloads the latest public `BeamMP.zip` release, verifies its GitHub-published SHA-256 digest, and places it in the active BeamNG user folder at `current/mods/multiplayer/beammp.zip`. BeamMP Launcher performs its own comparison against the current backend build hash when the game starts; if the GitHub Release asset does not match that backend build, the Launcher will update the file normally.

BeamMPTools resolves the user-folder base path from the BeamNG installation's `startup.ini`, the `%LOCALAPPDATA%\BeamNG\BeamNG.drive.ini` setting, or the default location. You can also select the user-folder base directory manually (or select its `current` subfolder); the choice is saved locally. The game and BeamMP Launcher must be closed while the mod package is replaced.

### 3. Launch BeamNG.drive

Select **Launch BeamNG** to start the game through Steam.

Steam integration allows your BeamNG.drive playtime to be tracked normally.

### 4. Launch BeamMP

Select **Launch BeamMP** to initialize the BeamMP Launcher and start BeamNG.drive through Steam.

This allows Steam to track your BeamNG.drive playtime while using BeamMP.

## Building from Source

### Development Environment

- Visual Studio with WinUI 3 development support.
- .NET SDK matching the project's target framework.
- Windows SDK required by the project.
- Windows App SDK.

### Build Steps

1. Clone or download this repository.
2. Open `BeamMPTools.sln` in Visual Studio.
3. Restore NuGet packages.
4. Select the `BeamMPTools.App` project as the startup project.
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
│   │
│   └── BeamMPTools.Core/
│       ├── Configuration/
│       ├── Detection/
│       ├── Installation/
│       ├── Launching/
│       ├── Logging/
│       └── Models/
│
├── BeamMPTools.sln
└── README.md
```

- **BeamMPTools.App** — WinUI 3 application, user interface, and MVVM presentation logic.
- **BeamMPTools.Core** — Core functionality, including environment detection, installation, launching, and logging.

## Troubleshooting

If you encounter problems:

1. Check whether BeamNG.drive and Steam are installed correctly.
2. Verify the BeamMP Launcher installation directory.
3. Try manually specifying the BeamMP installation directory if automatic detection fails.
4. Check the BeamNG user-folder path shown in the application. Select it manually if the detected location is not the one used by the game.
5. Close BeamNG.drive and BeamMP Launcher before installing or updating `BeamMP.zip`.
6. Check the application log for relevant error messages.
7. Report reproducible issues with the corresponding error messages.

## Contributing

Bug reports, feature suggestions, and code contributions are welcome.

Please provide clear reproduction steps when reporting bugs.

## License

See `LICENSE.txt` for licensing terms.

## Disclaimer

BeamMPTools is an independent community-developed utility.

It is not an official product of BeamMP, BeamNG GmbH, or Valve Corporation.

BeamNG.drive, BeamMP, and Steam are trademarks or product names of their respective owners.
