# BeamMPTools

<img width="512" height="512" alt="BeamMPTools Logo" src="https://github.com/Ace06-suzhou/BeamMPToolsWinUI/blob/master/src/LOGO/logo.png" />

**一个用于 BeamNG.drive 和 BeamMP 的轻量级 Windows 工具。**

BeamMPTools 是一款 Windows 桌面实用工具，用于简化 BeamNG.drive 与 BeamMP 环境检测、BeamMP Launcher 安装和更新、模组包预下载以及游戏启动。

本项目使用 **C# 和 WinUI 3** 构建，采用原生 Windows Fluent Design，并遵循系统浅色与深色模式设置。

## 功能

- **自动环境检测**
  - 检测已安装的 BeamNG.drive。
  - 定位现有的 BeamMP Launcher。
  - 识别相关游戏目录、启动器目录和用户数据目录。

- **BeamMP Launcher 安装与更新**
  - 安装或更新 BeamMP Launcher。
  - 支持选择默认安装位置或自定义文件夹。
  - 在适当情况下沿用自动检测到的 Launcher 目录。
  - 安装前下载并验证 Launcher 文件。
  - 可在安装或更新 Launcher 时，同时预下载 BeamMP 游戏模组包。

- **BeamNG 用户目录检测**
  - 按照 BeamMP Launcher 使用的配置来源解析 BeamNG 用户目录。
  - 依次检查游戏安装目录中的 `startup.ini`、`%LOCALAPPDATA%\BeamNG\BeamNG.drive.ini`，最后回退到默认用户目录。
  - 支持位于其他磁盘的用户目录。
  - 如果自动检测结果与游戏实际使用的目录不一致，允许手动选择。
  - 将手动选择的路径保存至 `%LOCALAPPDATA%\BeamMPTools\settings.json`。
  - 将模组包安装到所选或检测到的用户目录下的 `current\mods\multiplayer\beammp.zip`。

- **BeamMP 游戏模组预下载**
  - 从 BeamMP 官方 GitHub Releases 下载最新公开版 `BeamMP.zip`。
  - 使用对应 GitHub Release 发布的 SHA-256 摘要校验下载文件，校验成功后才替换本地文件。
  - 先下载到临时文件，验证通过后再替换现有模组包。
  - 保留 BeamMP Launcher 自身的版本和后端检查机制。

- **Steam 集成**
  - 通过 Steam 启动 BeamNG.drive。
  - 通过 Steam 集成启动 BeamMP，并让 Steam 正常跟踪 BeamNG.drive 游戏时长。

- **路径管理**
  - 自动检测相关安装路径。
  - 自动检测失败时，允许手动指定 BeamMP Launcher 安装目录。
  - 必要时允许手动指定 BeamNG 用户目录。

- **日志记录**
  - 显示应用程序活动和操作结果。
  - 提供错误信息，便于排查操作失败原因。

- **原生 Windows 界面**
  - 使用 WinUI 3 构建。
  - 使用 Fluent Design 控件。
  - 遵循 Windows 浅色和深色模式设置。

## 截图

<img width="1426" height="752" alt="BeamMPTools 截图" src="https://github.com/user-attachments/assets/39dc494f-06d0-4576-aae5-fc9b9157b949" />

## 系统要求

- Windows 10 / Windows 11（具体取决于当前构建所支持的最低 Windows 版本）。
- 已安装 Steam，以支持通过 Steam 启动游戏和跟踪游戏时长。
- 建议通过 Steam 安装 BeamNG.drive，以使用预期的 Steam 集成功能。
- 需要互联网连接，以安装或更新 BeamMP Launcher，以及按需下载 BeamMP 游戏模组包。

## 使用方法

### 1. 环境检测

启动 BeamMPTools。

程序会扫描系统，查找已安装的 BeamNG.drive 和 BeamMP Launcher。如果无法自动检测到 Launcher 安装目录，可以手动指定。

### 2. 安装或更新 BeamMP

选择 **安装 / 更新 BeamMP**，然后选择 Launcher 的安装位置：

- **默认位置** — 如果检测到了现有 Launcher，则使用其目录；全新安装时使用默认目录。
- **自定义位置** — 打开 Windows 文件夹选择器，让您指定其他安装目录。

检查所选目录并确认操作。

### 3. 预下载 BeamMP 游戏模组

**同时预下载 BeamMP 游戏模组**选项默认启用。启用后，BeamMPTools 会下载最新公开 Release 中的 `BeamMP.zip`，并使用 GitHub 为该 Release 发布的 SHA-256 摘要进行校验。校验成功后，文件会被安装到：

```text
<BeamNG 用户目录>\current\mods\multiplayer\beammp.zip
```

BeamMPTools 会从游戏目录中的 `startup.ini`、`%LOCALAPPDATA%\BeamNG\BeamNG.drive.ini` 或默认位置解析 BeamNG 用户目录。如果检测到的目录不是游戏实际使用的目录，可以手动选择正确位置。您可以选择用户目录根目录，也可以直接选择其中的 `current` 子目录。手动选择的路径会保存在 `%LOCALAPPDATA%\BeamMPTools\settings.json`。

**重要说明：** GitHub Release 的 SHA-256 校验只能确认下载文件与该 Release 发布的资产一致。BeamMP Launcher 启动时还会向 BeamMP 后端查询当前模组构建的哈希并进行独立检查。如果 Release 资产与后端当前构建不一致，Launcher 仍可能在启动时重新下载或更新模组包。因此，预下载并不保证 Launcher 一定跳过自身的更新检查。

替换模组包前，请关闭 BeamNG.drive 和 BeamMP Launcher。如果其中任意程序仍在运行，安装操作可能会被阻止，直到程序关闭。

### 4. 启动 BeamNG.drive

选择 **启动 BeamNG**，通过 Steam 启动游戏。Steam 随后可以正常跟踪 BeamNG.drive 的游戏时长。

### 5. 启动 BeamMP

选择 **启动 BeamMP**，初始化 BeamMP Launcher，并通过 Steam 集成流程启动 BeamNG.drive。这样在游玩 BeamMP 时，Steam 仍可跟踪 BeamNG.drive 的游戏时长。

## 从源代码构建

### 开发环境

- 支持 WinUI 3 开发的 Visual Studio。
- 与项目目标框架匹配的 .NET SDK。
- 项目所需的 Windows SDK。
- Windows App SDK。

### 构建步骤

1. 克隆或下载此仓库。
2. 在 Visual Studio 中打开 `BeamMPTools.sln`。
3. 还原 NuGet 包。
4. 将 `BeamMPTools.App` 设置为启动项目。
5. 选择适当的平台配置，例如 `x64`。
6. 生成并运行解决方案。

## 项目结构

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

- **BeamMPTools.App** — WinUI 3 应用程序、用户界面和 MVVM 表示逻辑。
- **BeamMPTools.Core** — 核心功能，包括环境检测、安装、启动和日志记录。

## 故障排除

1. 确认 BeamNG.drive 和 Steam 已正确安装。
2. 检查 BeamMP Launcher 安装目录；必要时手动选择。
3. 检查 BeamMPTools 显示的 BeamNG 用户目录。如果它与游戏实际使用的目录不同，请手动选择正确位置。
4. 安装或替换 `beammp.zip` 前，请关闭 BeamNG.drive 和 BeamMP Launcher。
5. 如果预下载后 BeamMP Launcher 仍重新下载模组包，可能是因为后端当前构建的哈希与 GitHub Release 资产不一致；这是 Launcher 自身的更新检查机制。
6. 查看应用程序日志以获取错误详情。
7. 提交问题时，请附上相关日志和可复现步骤。

## 贡献

欢迎提交错误报告、功能建议和代码贡献。报告问题时请提供清晰的复现步骤。

## 许可证

许可条款请参阅 `LICENSE.txt` 文件。

## 免责声明

BeamMPTools 是一个独立的社区开发工具，并非 BeamMP、BeamNG GmbH 或 Valve Corporation 的官方产品。

BeamNG.drive、BeamMP 和 Steam 是其各自所有者的商标或产品名称。
