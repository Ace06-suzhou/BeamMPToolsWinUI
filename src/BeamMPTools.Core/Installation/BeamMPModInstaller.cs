using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using BeamMPTools.Core.Models;

namespace BeamMPTools.Core.Installation;

/// <summary>
/// Downloads the official BeamMP client mod from the latest stable BeamMP release,
/// validates the GitHub-published SHA-256 digest and ZIP structure, then atomically
/// places beammp.zip in the active BeamNG user folder.
/// </summary>
public sealed class BeamMPModInstaller
{
    private const string LatestReleaseApi = "https://api.github.com/repos/BeamMP/BeamMP/releases/latest";
    private const string ReleaseAssetName = "BeamMP.zip";
    private const string InstalledFileName = "beammp.zip";
    private static readonly HttpClient HttpClient = CreateHttpClient();

    public string GetDestinationPath(string beamNGUserFolderBasePath)
    {
        if (string.IsNullOrWhiteSpace(beamNGUserFolderBasePath))
            throw new ArgumentException("BeamNG 用户目录不能为空。", nameof(beamNGUserFolderBasePath));

        return Path.Combine(
            Path.GetFullPath(beamNGUserFolderBasePath),
            "current",
            "mods",
            "multiplayer",
            InstalledFileName);
    }

    public async Task<BeamMPModInstallResult> InstallOrUpdateAsync(
        string beamNGUserFolderBasePath,
        IProgress<InstallProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(beamNGUserFolderBasePath))
            return BeamMPModInstallResult.Failed("BeamNG 用户目录不能为空。");

        string? temporaryPath = null;

        try
        {
            progress?.Report(new InstallProgress("正在查询 BeamMP 官方模组版本…"));
            ReleaseAsset release = await GetLatestReleaseAssetAsync(cancellationToken);

            string destinationPath = GetDestinationPath(beamNGUserFolderBasePath);
            string? destinationDirectory = Path.GetDirectoryName(destinationPath);
            if (string.IsNullOrWhiteSpace(destinationDirectory))
                throw new InvalidOperationException("无法确定 BeamMP 模组目标目录。");

            Directory.CreateDirectory(destinationDirectory);

            string expectedSha256 = NormalizeSha256(
                !string.IsNullOrWhiteSpace(release.Digest)
                    ? release.Digest
                    : await DownloadChecksumAsync(release.ChecksumUrl, cancellationToken));

            if (File.Exists(destinationPath))
            {
                progress?.Report(new InstallProgress("正在检查已安装的 BeamMP 模组…"));
                string existingHash = await ComputeSha256Async(destinationPath, cancellationToken);
                if (string.Equals(existingHash, expectedSha256, StringComparison.OrdinalIgnoreCase))
                {
                    progress?.Report(new InstallProgress("BeamMP 模组已是最新版本。"));
                    return new BeamMPModInstallResult(
                        true,
                        release.Version,
                        destinationPath,
                        AlreadyCurrent: true,
                        ErrorMessage: null);
                }
            }

            // Do not replace a package while the game or Launcher may be using it.
            EnsureBeamNGAndLauncherAreClosed();

            temporaryPath = Path.Combine(
                destinationDirectory,
                $"{InstalledFileName}.{Guid.NewGuid():N}.download");

            Exception? lastException = null;
            string[] downloadUrls =
            {
                "https://ghproxy.net/" + release.DownloadUrl,
                release.DownloadUrl
            };

            bool downloaded = false;
            foreach (string downloadUrl in downloadUrls.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                cancellationToken.ThrowIfCancellationRequested();
                TryDelete(temporaryPath);

                try
                {
                    Uri uri = new(downloadUrl);
                    progress?.Report(new InstallProgress($"正在从 {uri.Host} 下载 BeamMP 模组 {release.Version}…"));

                    await DownloadToFileAsync(
                        downloadUrl,
                        temporaryPath,
                        release.Size,
                        progress,
                        cancellationToken);

                    progress?.Report(new InstallProgress("正在校验 BeamMP 模组文件…"));
                    await ValidateDownloadedZipAsync(
                        temporaryPath,
                        expectedSha256,
                        release.Size,
                        cancellationToken);

                    downloaded = true;
                    break;
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    lastException = exception;
                    TryDelete(temporaryPath);
                }
            }

            if (!downloaded)
            {
                return BeamMPModInstallResult.Failed(
                    "BeamMP 模组下载失败。" +
                    (lastException is null ? string.Empty : $"原因：{lastException.Message}"));
            }

            cancellationToken.ThrowIfCancellationRequested();
            EnsureBeamNGAndLauncherAreClosed();

            progress?.Report(new InstallProgress("校验完成，正在安装 BeamMP 模组…"));
            File.Move(temporaryPath, destinationPath, overwrite: true);
            temporaryPath = null;

            progress?.Report(new InstallProgress("BeamMP 模组安装完成。"));
            return new BeamMPModInstallResult(
                true,
                release.Version,
                destinationPath,
                AlreadyCurrent: false,
                ErrorMessage: null);
        }
        catch (OperationCanceledException)
        {
            TryDelete(temporaryPath);
            throw;
        }
        catch (Exception exception)
        {
            TryDelete(temporaryPath);
            return BeamMPModInstallResult.Failed(exception.Message);
        }
    }

    private static async Task<ReleaseAsset> GetLatestReleaseAssetAsync(CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, LatestReleaseApi);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        request.Headers.UserAgent.ParseAdd("BeamMPTools-WinUI3/1.1");
        request.Headers.TryAddWithoutValidation("X-GitHub-Api-Version", "2022-11-28");

        using HttpResponseMessage response = await HttpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            token);
        response.EnsureSuccessStatusCode();

        await using Stream stream = await response.Content.ReadAsStreamAsync(token);
        using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: token);
        JsonElement root = document.RootElement;

        string version = root.TryGetProperty("tag_name", out JsonElement tagElement)
            ? tagElement.GetString() ?? "latest"
            : "latest";

        if (!root.TryGetProperty("assets", out JsonElement assets) ||
            assets.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException("BeamMP 最新 Release 没有可用的资产列表。");
        }

        string? downloadUrl = null;
        string? digest = null;
        string? checksumUrl = null;
        long size = 0;

        foreach (JsonElement asset in assets.EnumerateArray())
        {
            string name = asset.TryGetProperty("name", out JsonElement nameElement)
                ? nameElement.GetString() ?? string.Empty
                : string.Empty;

            string browserUrl = asset.TryGetProperty("browser_download_url", out JsonElement urlElement)
                ? urlElement.GetString() ?? string.Empty
                : string.Empty;

            if (string.Equals(name, ReleaseAssetName, StringComparison.OrdinalIgnoreCase))
            {
                downloadUrl = browserUrl;
                digest = asset.TryGetProperty("digest", out JsonElement digestElement)
                    ? digestElement.GetString()
                    : null;
                size = asset.TryGetProperty("size", out JsonElement sizeElement) &&
                       sizeElement.TryGetInt64(out long parsedSize)
                    ? parsedSize
                    : 0;
            }
            else if (string.Equals(name, ReleaseAssetName + ".sha256", StringComparison.OrdinalIgnoreCase))
            {
                checksumUrl = browserUrl;
            }
        }

        if (!Uri.TryCreate(downloadUrl, UriKind.Absolute, out Uri? downloadUri) ||
            downloadUri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidDataException(
                $"BeamMP 最新稳定版本 {version} 中没有有效的 {ReleaseAssetName} 下载资产。");
        }

        if (size <= 0)
            throw new InvalidDataException("GitHub Release 未提供有效的 BeamMP.zip 文件大小。");

        if (string.IsNullOrWhiteSpace(digest) &&
            (!Uri.TryCreate(checksumUrl, UriKind.Absolute, out Uri? checksumUri) ||
             checksumUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidDataException("BeamMP Release 没有提供可用的 SHA-256 校验信息。");
        }

        return new ReleaseAsset(version, downloadUri.ToString(), size, digest, checksumUrl);
    }

    private static async Task<string> DownloadChecksumAsync(string? checksumUrl, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(checksumUrl))
            throw new InvalidDataException("没有可用的官方 SHA-256 校验文件。");

        using HttpResponseMessage response = await HttpClient.GetAsync(
            checksumUrl,
            HttpCompletionOption.ResponseHeadersRead,
            token);
        response.EnsureSuccessStatusCode();

        string content = await response.Content.ReadAsStringAsync(token);
        Match match = Regex.Match(content, @"\b[0-9a-fA-F]{64}\b");
        if (!match.Success)
            throw new InvalidDataException("BeamMP 官方 SHA-256 校验文件格式无效。");

        return match.Value;
    }

    private static async Task DownloadToFileAsync(
        string url,
        string destinationPath,
        long expectedSize,
        IProgress<InstallProgress>? progress,
        CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        using HttpResponseMessage response = await HttpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            token);
        response.EnsureSuccessStatusCode();

        long? responseSize = response.Content.Headers.ContentLength;
        if (responseSize.HasValue && responseSize.Value != expectedSize)
            throw new InvalidDataException("下载源返回的文件大小与 GitHub Release 元数据不一致。");

        await using Stream input = await response.Content.ReadAsStreamAsync(token);
        await using var output = new FileStream(
            destinationPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 128 * 1024,
            options: FileOptions.Asynchronous | FileOptions.SequentialScan);

        byte[] buffer = new byte[128 * 1024];
        long received = 0;
        int lastPercent = -1;
        int read;

        while ((read = await input.ReadAsync(buffer.AsMemory(0, buffer.Length), token)) > 0)
        {
            await output.WriteAsync(buffer.AsMemory(0, read), token);
            received += read;

            int percent = (int)Math.Clamp(received * 100d / expectedSize, 0, 100);
            if (percent == 100 || percent >= lastPercent + 2)
            {
                lastPercent = percent;
                progress?.Report(new InstallProgress(
                    "正在下载 BeamMP 模组…",
                    received,
                    expectedSize));
            }
        }

        await output.FlushAsync(token);

        if (received != expectedSize)
        {
            throw new InvalidDataException(
                $"BeamMP.zip 下载不完整：预期 {expectedSize:N0} 字节，实际收到 {received:N0} 字节。");
        }
    }

    private static async Task ValidateDownloadedZipAsync(
        string filePath,
        string expectedSha256,
        long expectedSize,
        CancellationToken token)
    {
        var fileInfo = new FileInfo(filePath);
        if (!fileInfo.Exists || fileInfo.Length <= 0 || fileInfo.Length != expectedSize)
            throw new InvalidDataException("BeamMP.zip 文件大小异常。");

        await using (FileStream stream = File.OpenRead(filePath))
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false))
        {
            if (archive.Entries.Count == 0)
                throw new InvalidDataException("BeamMP.zip 中没有任何文件。");

            // Read entry metadata to ensure the central directory is parseable.
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                token.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(entry.FullName))
                    throw new InvalidDataException("BeamMP.zip 包含无效的文件条目。");
            }
        }

        string actualSha256 = await ComputeSha256Async(filePath, token);
        if (!string.Equals(actualSha256, expectedSha256, StringComparison.OrdinalIgnoreCase))
            throw new CryptographicException("BeamMP.zip 的 SHA-256 校验失败，未替换现有文件。");
    }

    private static async Task<string> ComputeSha256Async(string filePath, CancellationToken token)
    {
        await using FileStream stream = new(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 128 * 1024,
            options: FileOptions.Asynchronous | FileOptions.SequentialScan);

        byte[] hash = await SHA256.HashDataAsync(stream, token);
        return Convert.ToHexString(hash);
    }

    private static string NormalizeSha256(string digest)
    {
        string value = digest.Trim();
        if (value.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
            value = value["sha256:".Length..].Trim();

        if (!Regex.IsMatch(value, @"\A[0-9a-fA-F]{64}\z", RegexOptions.CultureInvariant))
            throw new InvalidDataException("GitHub Release 返回的摘要不是有效的 SHA-256。");

        return value;
    }

    private static void EnsureBeamNGAndLauncherAreClosed()
    {
        string[] processNames =
        {
            "BeamNG.drive",
            "BeamNG.drive.x64",
            "BeamNG.drive.x64.Release",
            "BeamMP-Launcher",
            "BeamMP"
        };

        foreach (string processName in processNames)
        {
            Process[] processes = Process.GetProcessesByName(processName);
            foreach (Process process in processes)
            {
                using (process)
                {
                    if (!process.HasExited)
                    {
                        throw new InvalidOperationException(
                            $"{processName} 当前正在运行。请先退出 BeamNG.drive 和 BeamMP Launcher，再更新游戏模组包。");
                    }
                }
            }
        }
    }

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(5)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("BeamMPTools-WinUI3/1.1");
        return client;
    }

    private static void TryDelete(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
            // Keep the original failure reason.
        }
    }

    private sealed record ReleaseAsset(
        string Version,
        string DownloadUrl,
        long Size,
        string? Digest,
        string? ChecksumUrl);
}
