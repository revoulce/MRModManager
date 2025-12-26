using System.Runtime.InteropServices;

using MRModManager.Core.Entities;
using MRModManager.Core.Interfaces;

namespace MRModManager.Infrastructure.Services;

public partial class SymlinkDeploymentService(IGameService gameService) {
    [DllImport("kernel32.dll", EntryPoint = "CreateSymbolicLinkW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CreateSymbolicLink(string lpSymlinkFileName, string lpTargetFileName, int dwFlags);

    private const int SymbolicLinkFlagFile = 0x0;
    private const int SymbolicLinkFlagAllowUnprivilegedCreate = 0x2;

    public void Deploy(List<Mod> mods, string gamePath) {
        string paksPath = gameService.GetPaksPath(gamePath);
        string modsDir = Path.Combine(paksPath, "~mods");

        if (!Directory.Exists(modsDir)) Directory.CreateDirectory(modsDir);

        string[] existingFiles = Directory.GetFiles(modsDir);

        foreach (string file in existingFiles) {
            try { File.Delete(file); }
            catch { }
        }

        var activeMods = mods.Where(m => m.IsEnabled).OrderBy(m => m.LoadOrder).ToList();

        foreach (Mod mod in activeMods) {
            foreach (ModFile file in mod.Files) {
                var linkName = $"{mod.LoadOrder:D3}_{file.FileName}";
                string linkPath = Path.Combine(modsDir, linkName);

                string sourcePath = Path.Combine(mod.StoragePath, file.RelativePath);

                CreateLink(linkPath, sourcePath);
            }
        }
    }

    private void CreateLink(string linkPath, string sourcePath) {
        bool result = CreateSymbolicLink(
            linkPath,
            sourcePath,
            SymbolicLinkFlagFile | SymbolicLinkFlagAllowUnprivilegedCreate
        );

        if (!result) {
            result = CreateSymbolicLink(linkPath, sourcePath, SymbolicLinkFlagFile);
        }

        if (!result) {
            int error = Marshal.GetLastWin32Error();

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                $"[ERROR] Failed to create symlink for {Path.GetFileName(linkPath)}. Error Code: {error}"
            );

            Console.WriteLine("Try running as Administrator or enable Windows Developer Mode.");
            Console.ResetColor();
        }
        else {
            Console.WriteLine($"Linked: {Path.GetFileName(linkPath)} -> {Path.GetFileName(sourcePath)}");
        }
    }
}
