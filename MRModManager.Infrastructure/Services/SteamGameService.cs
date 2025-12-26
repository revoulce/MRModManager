using System.Text.RegularExpressions;

using Microsoft.Win32;

using MRModManager.Core.Interfaces;

namespace MRModManager.Infrastructure.Services;

public partial class SteamGameService : IGameService {
    private const string SteamAppId = "2767030";

#region IGameService Members
    public async Task<string?> FindGamePathAsync() {
        return await Task.Run(() => {
                try {
                    string? steamPath = GetSteamPath();

                    if (string.IsNullOrEmpty(steamPath)) return null;

                    List<string> libraryPaths = GetLibraryPaths(steamPath);

                    foreach (string fullGamePath in
                        from libPath in libraryPaths
                        let manifestPath = Path.Combine(libPath, "steamapps", $"appmanifest_{SteamAppId}.acf")
                        where File.Exists(manifestPath)
                        let installDir = GetInstallDirFromManifest(manifestPath)
                        where !string.IsNullOrEmpty(installDir)
                        select Path.Combine(libPath, "steamapps", "common", installDir) into fullGamePath
                        where ValidateGamePath(fullGamePath)
                        select fullGamePath)
                        return fullGamePath;
                }
                catch (Exception ex) {
                    Console.WriteLine($"Error finding game: {ex.Message}");
                }

                return null;
            }
        );
    }

    public bool ValidateGamePath(string path) {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path)) return false;

        string exePath = Path.Combine(path, "MarvelGame", "Marvel", "Binaries", "Win64", "Marvel-Win64-Shipping.exe");

        return File.Exists(exePath);
    }

    public string GetPaksPath(string gameRootPath)
        => Path.Combine(gameRootPath, "MarvelGame", "Marvel", "Content", "Paks");
#endregion

    private string? GetSteamPath() {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
        var path = key?.GetValue("SteamPath") as string;

        return path?.Replace('/', Path.DirectorySeparatorChar);
    }

    private List<string> GetLibraryPaths(string steamPath) {
        var paths = new List<string> { steamPath, };
        string vdfPath = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");

        if (!File.Exists(vdfPath)) return paths.Distinct().ToList();

        string content = File.ReadAllText(vdfPath);

        MatchCollection matches = LibraryRegex().Matches(content);

        foreach (Match match in matches) {
            if (match.Groups.Count <= 1) continue;

            string path = match.Groups[1].Value.Replace(@"\\", "\\");
            paths.Add(path);
        }

        return paths.Distinct().ToList();
    }

    private string? GetInstallDirFromManifest(string manifestPath) {
        string content = File.ReadAllText(manifestPath);

        Match match = InstallRegex().Match(content);

        return match.Success ? match.Groups[1].Value : null;
    }

    [GeneratedRegex("\"path\"\\s+\"([^\"]+)\"")]
    private static partial Regex LibraryRegex();

    [GeneratedRegex("\"installdir\"\\s+\"([^\"]+)\"")]
    private static partial Regex InstallRegex();
}
