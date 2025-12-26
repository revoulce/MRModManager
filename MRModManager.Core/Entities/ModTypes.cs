namespace MRModManager.Core.Entities;

public enum ModFileType {
    Pak,
    Utoc,
    Ucas,
    Unknown,
}

public class ModFile {
    public string FileName { get; set; }
    public string RelativePath { get; set; }
    public ModFileType Type { get; set; }
}

public class Mod {
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "Unknown Mod";
    public bool IsEnabled { get; set; } = true;
    public int LoadOrder { get; set; } = 0;

    public string StoragePath { get; set; }

    public List<ModFile> Files { get; set; } = [];
}
