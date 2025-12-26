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
Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
