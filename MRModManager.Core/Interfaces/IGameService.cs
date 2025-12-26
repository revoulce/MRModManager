namespace MRModManager.Core.Interfaces;

public interface IGameService {
    Task<string?> FindGamePathAsync();

    bool ValidateGamePath(string path);

    string GetPaksPath(string gameRootPath);
}
