using System.IO.Compression;
using System.Text.Json;

using MRModManager.Core.Entities;

namespace MRModManager.Infrastructure.Services;

public class ModManagerService {
    private readonly string _dbPath;
    private readonly string _storageRoot;

    public ModManagerService() {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        _storageRoot = Path.Combine(appData, "MRModManager", "Mods");
        _dbPath = Path.Combine(appData, "MRModManager", "mods.json");

        if (!Directory.Exists(_storageRoot)) Directory.CreateDirectory(_storageRoot);
        LoadDatabase();
    }

    public List<Mod> InstalledMods { get; private set; } = [];

    public async Task<Mod> ImportModAsync(string zipPath) {
        var modId = Guid.NewGuid().ToString();
        string modStoragePath = Path.Combine(_storageRoot, modId);
        Directory.CreateDirectory(modStoragePath);

        var newMod = new Mod {
            Id = modId,
            StoragePath = modStoragePath,
            Name = Path.GetFileNameWithoutExtension(zipPath),
            LoadOrder = InstalledMods.Count + 1,
        };

        ZipFile.ExtractToDirectory(zipPath, modStoragePath);

        string[] allFiles = Directory.GetFiles(modStoragePath, "*.*", SearchOption.AllDirectories);

        foreach (string filePath in allFiles) {
            string ext = Path.GetExtension(filePath).ToLower();

            if (ext == ".pak" || ext == ".utoc" || ext == ".ucas") {
                newMod.Files.Add(
                    new ModFile {
                        FileName = Path.GetFileName(filePath),
                        RelativePath = Path.GetRelativePath(modStoragePath, filePath),
                        Type = ext switch {
                            ".pak"  => ModFileType.Pak,
                            ".utoc" => ModFileType.Utoc,
                            ".ucas" => ModFileType.Ucas,
                            _       => throw new ArgumentOutOfRangeException(ext),
                        },
                    }
                );
            }
        }

        if (newMod.Files.Count == 0) {
            Directory.Delete(modStoragePath, true);

            throw new Exception("No valid mod files (.pak/.utoc/.ucas) found in archive.");
        }

        InstalledMods.Add(newMod);
        SaveDatabase();

        return newMod;
    }

    private void SaveDatabase() {
        string json = JsonSerializer.Serialize(InstalledMods, new JsonSerializerOptions { WriteIndented = true, });
        File.WriteAllText(_dbPath, json);
    }

    private void LoadDatabase() {
        if (!File.Exists(_dbPath)) return;

        string json = File.ReadAllText(_dbPath);
        InstalledMods = JsonSerializer.Deserialize<List<Mod>>(json) ?? [];
    }
}
