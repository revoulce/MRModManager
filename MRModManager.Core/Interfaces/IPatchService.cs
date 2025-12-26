namespace MRModManager.Core.Interfaces;

public interface IPatchService {
    bool IsPatchInstalled(string gameRootPath);

    Task InstallPatchAsync(string gameRootPath, string patchSourcePath);
}
