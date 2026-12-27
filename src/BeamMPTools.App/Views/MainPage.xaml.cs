using System.IO;
using BeamMPTools.App.ViewModels;
using BeamMPTools.Core.Configuration;
using BeamMPTools.Core.Detection;
using BeamMPTools.Core.Installation;
using BeamMPTools.Core.Launching;
using BeamMPTools.Core.Logging;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace BeamMPTools.App.Views;

public sealed partial class MainPage : Page
{
    public MainViewModel ViewModel { get; }

    public MainPage()
    {
        InitializeComponent();

        var logger = new AppLogger();
        ViewModel = new MainViewModel(
            new PathDetector(),
            new ClientInstaller(),
            new BeamMPModInstaller(),
            new BeamNGUserFolderDetector(),
            new BeamMPToolsSettingsStore(),
            new SteamLauncher(logger),
            logger,
            DispatcherQueue.GetForCurrentThread() ?? throw new InvalidOperationException("找不到 UI DispatcherQueue。"));

        DataContext = ViewModel;
        Loaded += MainPage_Loaded;
    }

    private async void MainPage_Loaded(object sender, RoutedEventArgs e)
    {
        await ViewModel.InitializeAsync();
    }

    private async void ChooseBeamMPInstallPath_Click(
    object sender,
    RoutedEventArgs e)
    {
        var picker = new FolderPicker
        {
            SuggestedStartLocation = PickerLocationId.ComputerFolder
        };

        picker.FileTypeFilter.Add("*");

        IntPtr hwnd = WinRT.Interop.WindowNative.GetWindowHandle(
            App.MainWindowInstance!);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        StorageFolder? folder = await picker.PickSingleFolderAsync();

        if (folder is null)
            return;

        if (!ViewModel.SetBeamMPInstallPath(folder.Path))
        {
            var dialog = new ContentDialog
            {
                Title = "目录无效",
                Content = "所选目录中没有找到 BeamMP-Launcher.exe 或 BeamMP.exe，请选择正确的安装目录。",
                CloseButtonText = "确定",
                XamlRoot = XamlRoot
            };

            await dialog.ShowAsync();
        }
    }
    private async void ResetBeamMPInstallPath_Click(
    object sender,
    RoutedEventArgs e)
    {
        ViewModel.ClearManualBeamMPInstallPath();

        await ViewModel.DetectAsync();
    }
    private async Task<string?> PickFolderPathAsync()
    {
        var picker = new FolderPicker
        {
            SuggestedStartLocation = PickerLocationId.ComputerFolder
        };

        picker.FileTypeFilter.Add("*");

        IntPtr hwnd = WinRT.Interop.WindowNative.GetWindowHandle(
            App.MainWindowInstance!);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        StorageFolder? folder = await picker.PickSingleFolderAsync();
        return folder?.Path;
    }

    private async void ChooseBeamNGUserFolder_Click(object sender, RoutedEventArgs e)
    {
        string? selectedPath = await PickFolderPathAsync();
        if (selectedPath is null)
            return;

        if (!ViewModel.SetBeamNGUserFolderPath(selectedPath))
        {
            var dialog = new ContentDialog
            {
                Title = "目录无效",
                Content = "无法使用所选目录。请选择 BeamNG 用户数据根目录，或直接选择其中的 current 文件夹。",
                CloseButtonText = "确定",
                XamlRoot = XamlRoot
            };

            await dialog.ShowAsync();
        }
    }

    private async void ResetBeamNGUserFolder_Click(object sender, RoutedEventArgs e)
    {
        await ViewModel.ResetBeamNGUserFolderPathAsync();
    }

    private async void InstallButton_Click(object sender, RoutedEventArgs e)
    {
        string defaultDirectory = ViewModel.GetDefaultBeamMPInstallPath();

        var locationDialog = new ContentDialog
        {
            Title = "选择 BeamMP 安装位置",
            Content = $"默认位置：\n{defaultDirectory}\n\n请选择 Launcher 的安装位置。",
            PrimaryButtonText = "默认位置",
            SecondaryButtonText = "自定义位置",
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = XamlRoot
        };

        ContentDialogResult choice = await locationDialog.ShowAsync();

        string targetDirectory;
        if (choice == ContentDialogResult.Primary)
        {
            targetDirectory = defaultDirectory;
        }
        else if (choice == ContentDialogResult.Secondary)
        {
            string? selectedLauncherDirectory = await PickFolderPathAsync();
            if (selectedLauncherDirectory is null)
                return;

            targetDirectory = selectedLauncherDirectory;
        }
        else
        {
            return;
        }

        bool installModPackage = InstallBeamMPModCheckBox.IsChecked == true;
        string? beamNGUserFolderBasePath = ViewModel.BeamNGUserFolderBasePath;

        if (installModPackage &&
            (!ViewModel.HasBeamNGInstalled || string.IsNullOrWhiteSpace(ViewModel.BeamNGUserFolderBasePath)) &&
            string.IsNullOrWhiteSpace(ViewModel.BeamNGUserFolderLaunchOverride))
        {
            var missingGameDialog = new ContentDialog
            {
                Title = "需要指定 BeamNG 用户目录",
                Content = "没有找到可用的 BeamNG 用户目录。你可以手动选择用户数据根目录，或者只安装 BeamMP Launcher。",
                PrimaryButtonText = "选择用户目录",
                SecondaryButtonText = "仅安装 Launcher",
                CloseButtonText = "取消",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = XamlRoot
            };

            ContentDialogResult missingGameChoice = await missingGameDialog.ShowAsync();
            if (missingGameChoice == ContentDialogResult.Primary)
            {
                string? selectedUserFolder = await PickFolderPathAsync();
                if (selectedUserFolder is null)
                    return;

                if (!ViewModel.SetBeamNGUserFolderPath(selectedUserFolder))
                {
                    var invalidFolderDialog = new ContentDialog
                    {
                        Title = "目录无效",
                        Content = "无法使用所选目录。请选择 BeamNG 用户数据根目录，或直接选择其中的 current 文件夹。",
                        CloseButtonText = "确定",
                        XamlRoot = XamlRoot
                    };

                    await invalidFolderDialog.ShowAsync();
                    return;
                }

                beamNGUserFolderBasePath = ViewModel.BeamNGUserFolderBasePath;
            }
            else if (missingGameChoice == ContentDialogResult.Secondary)
            {
                installModPackage = false;
            }
            else
            {
                return;
            }
        }

        string modDestination = string.IsNullOrWhiteSpace(beamNGUserFolderBasePath)
            ? string.Empty
            : Path.Combine(beamNGUserFolderBasePath, "current", "mods", "multiplayer", "beammp.zip");

        bool launcherExists =
            File.Exists(Path.Combine(targetDirectory, "BeamMP-Launcher.exe")) ||
            File.Exists(Path.Combine(targetDirectory, "BeamMP.exe"));

        string operationText = launcherExists
            ? "更新 BeamMP Launcher"
            : "安装 BeamMP Launcher";

        string confirmationContent = $"{operationText}\n\nLauncher 目录：\n{targetDirectory}";
        if (installModPackage)
        {
            confirmationContent +=
                $"\n\n同时下载并安装 BeamMP 游戏模组：\n{modDestination}";
        }

        confirmationContent += "\n\n请确认目录正确，并在操作前关闭 BeamNG.drive 和 BeamMP Launcher。";

        var confirmDialog = new ContentDialog
        {
            Title = "确认操作",
            Content = confirmationContent,
            PrimaryButtonText = "开始",
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = XamlRoot
        };

        if (await confirmDialog.ShowAsync() != ContentDialogResult.Primary)
            return;

        await ViewModel.InstallAsync(
            targetDirectory,
            installModPackage,
            beamNGUserFolderBasePath);
    }
}