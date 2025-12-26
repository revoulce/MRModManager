using MRModManager.Core.Entities;
using MRModManager.Infrastructure.Services;

Console.WriteLine("=== Marvel Rivals Mod Manager (Prototype) ===");

var gameService = new SteamGameService();
var patchService = new BypassPatchService();

Console.Write("Searching for Marvel Rivals (scanning Steam libraries)... ");
string? gamePath = await gameService.FindGamePathAsync();

if (gamePath == null) {
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("AUTO-DETECT FAILED.");
    Console.ResetColor();

    while (true) {
        Console.WriteLine("\nPlease enter the path to 'Marvel Rivals' folder manually:");
        Console.WriteLine(@"(Example: D:\Games\Steam\steamapps\common\MarvelRivals)");
        Console.Write("> ");
        string? input = Console.ReadLine()?.Trim('"');

        if (gameService.ValidateGamePath(input)) {
            gamePath = input;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Path validated successfully!");
            Console.ResetColor();

            break;
        }

        Console.ForegroundColor = ConsoleColor.Red;

        Console.WriteLine(
            "Error: Could not find 'MarvelGame/Marvel/Binaries/Win64/Marvel-Win64-Shipping.exe' in that folder."
        );

        Console.ResetColor();
    }
}
else {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"FOUND!\nPath: {gamePath}");
    Console.ResetColor();
}

Console.ResetColor();
Console.Write("Checking UTOC Bypass Patch... ");
bool isPatched = patchService.IsPatchInstalled(gamePath);

if (isPatched) {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("INSTALLED.");
}
else {
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("MISSING.");
    Console.WriteLine("Note: In the full version, we will auto-install it here.");
}

Console.ResetColor();
Console.WriteLine($"\nPaks location: {gameService.GetPaksPath(gamePath)}");

Console.WriteLine("\n=== Mod Manager Core Test ===");

var modService = new ModManagerService();
var deployService = new SymlinkDeploymentService(gameService);

while (true) {
    Console.WriteLine($"\nInstalled Mods: {modService.InstalledMods.Count}");

    foreach (Mod m in modService.InstalledMods)
        Console.WriteLine($" - [{m.LoadOrder}] {m.Name} (Enabled: {m.IsEnabled}) Files: {m.Files.Count}");

    Console.WriteLine("\nCommands:");
    Console.WriteLine("1. Import Mod (.zip)");
    Console.WriteLine("2. Deploy (Apply Mods to Game)");
    Console.WriteLine("3. Exit");
    Console.Write("> ");

    string? key = Console.ReadLine();

    if (key == "1") {
        Console.WriteLine("Enter path to .zip file:");
        string? zipPath = Console.ReadLine()?.Trim('"');

        if (File.Exists(zipPath)) {
            try {
                Console.WriteLine("Importing...");
                Mod mod = await modService.ImportModAsync(zipPath);
                Console.WriteLine($"Success! Imported '{mod.Name}' with {mod.Files.Count} files.");
            }
            catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        else {
            Console.WriteLine("File not found.");
        }
    }
    else if (key == "2") {
        Console.WriteLine("Deploying mods...");

        try {
            deployService.Deploy(modService.InstalledMods, gamePath);
            Console.WriteLine("Done! Check 'MarvelGame/Marvel/Content/Paks/~mods' folder.");
        }
        catch (Exception ex) {
            Console.WriteLine($"Deploy Error: {ex.Message}");
        }
    }
    else if (key == "3") break;
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
