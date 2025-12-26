using MRModManager.Core.Interfaces;

namespace MRModManager.Infrastructure.Services;

public class BypassPatchService : IPatchService {
#region IPatchService Members
    public bool IsPatchInstalled(string gameRootPath) {
        string dllPath = Path.Combine(gameRootPath, "MarvelGame", "Marvel", "Binaries", "Win64", "dsound.dll");

        return File.Exists(dllPath);
    }

    public async Task InstallPatchAsync(string gameRootPath, string patchSourcePath) {
        string targetDir = Path.Combine(gameRootPath, "MarvelGame", "Marvel", "Binaries", "Win64");

        string[] files = Directory.GetFiles(patchSourcePath, "*.*", SearchOption.AllDirectories);

        foreach (string file in files) {
            string relativePath = Path.GetRelativePath(patchSourcePath, file);
            string destFile = Path.Combine(targetDir, relativePath);

            string? destDir = Path.GetDirectoryName(destFile);
            if (!Directory.Exists(destDir)) Directory.CreateDirectory(destDir!);

            File.Copy(file, destFile, true);
        }

        await Task.CompletedTask;
    }
#endregion
}
