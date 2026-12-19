using System.Diagnostics;\nusing System.IO;\nusing System.Linq;\nusing System.Threading;\nusing System.Threading.Tasks;
using System.IO.Compression;
using System.Net.Http;
using System.Text.Json;

namespace RhythmPlus;

public sealed record ReleaseInfo(string Tag, Version Version, Uri AssetUrl, string AssetName);

public static class Updater
{
    private const string ReleaseApi = "https://api.github.com/repos/Allvexn/Rhythm-/releases/latest";
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromMinutes(3) };
    static Updater() { Client.DefaultRequestHeaders.UserAgent.ParseAdd("RhythmPlus-Updater/1.0"); }

    public static Version CurrentVersion => typeof(Updater).Assembly.GetName().Version ?? new Version(1,0,0);

    public static async Task<ReleaseInfo?> GetLatestAsync(CancellationToken token = default)
    {
        using var response = await Client.GetAsync(ReleaseApi, token);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));
        var root = doc.RootElement;
        var tag = root.GetProperty("tag_name").GetString() ?? "v0.0.0";
        var versionText = tag.TrimStart('v','V');
        if (!Version.TryParse(versionText, out var version)) throw new InvalidDataException($"Invalid release version: {tag}");
        var assets = root.GetProperty("assets").EnumerateArray();
        foreach (var asset in assets)
        {
            var name = asset.GetProperty("name").GetString() ?? "";
            if (name.Equals("RhythmPlus-win-x64.zip", StringComparison.OrdinalIgnoreCase))
                return new ReleaseInfo(tag, version, new Uri(asset.GetProperty("browser_download_url").GetString()!), name);
        }
        throw new InvalidDataException("The latest GitHub release does not contain RhythmPlus-win-x64.zip.");
    }

    public static async Task<string> CheckAndInstallAsync(IProgress<double>? progress = null, CancellationToken token = default)
    {
        var release = await GetLatestAsync(token);
        if (release is null) return "No published release yet.";
        if (release.Version <= CurrentVersion) return $"You're up to date ({CurrentVersion}).";
        var currentExe = Environment.ProcessPath ?? throw new InvalidOperationException("Cannot locate the running application.");
        var temp = Path.Combine(Path.GetTempPath(), "RhythmPlus-update-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        var zipPath = Path.Combine(temp, release.AssetName);
        using (var response = await Client.GetAsync(release.AssetUrl, HttpCompletionOption.ResponseHeadersRead, token))
        {
            response.EnsureSuccessStatusCode();
            var total = response.Content.Headers.ContentLength ?? -1;
            await using var source = await response.Content.ReadAsStreamAsync(token);
            await using var destination = File.Create(zipPath);
            var buffer = new byte[81920]; long read = 0; int count;
            while ((count = await source.ReadAsync(buffer, token)) > 0)
            {
                await destination.WriteAsync(buffer.AsMemory(0,count), token); read += count;
                if (total > 0) progress?.Report((double)read / total);
            }
        }
        ZipFile.ExtractToDirectory(zipPath, temp, true);
        var newExe = Directory.GetFiles(temp, "RhythmPlus.exe", SearchOption.AllDirectories).FirstOrDefault()
            ?? throw new InvalidDataException("The release archive does not contain RhythmPlus.exe.");
        var script = Path.Combine(temp, "install-update.cmd");
        var escapedExe = currentExe.Replace("%","%%");
        var escapedNew = newExe.Replace("%","%%");
        var escapedTemp = temp.Replace("%","%%");
        await File.WriteAllTextAsync(script,
            "@echo off\r\n" +
            "timeout /t 2 /nobreak >nul\r\n" +
            $"copy /y \"{escapedNew}\" \"{escapedExe}\" >nul\r\n" +
            $"if errorlevel 1 (echo Update failed. & pause & exit /b 1)\r\n" +
            $"start \"\" \"{escapedExe}\"\r\n" +
            $"rmdir /s /q \"{escapedTemp}\"\r\n", token);
        Process.Start(new ProcessStartInfo("cmd.exe", $"/c \"{script}\"") { CreateNoWindow = true, UseShellExecute = false });
        return $"Installing {release.Tag}. Rhythm+ will restart.";
    }
}
