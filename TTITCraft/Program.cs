using OpenTK.Windowing.Common;
using TTITCraft.GameStates;

namespace TTITCraft;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Starting TTITCraft...");
        using (Game game = new Game(1280, 720, "TTITCraft", new GameplayState()))
        {
            game.VSync = args.Contains("-vsync") ? VSyncMode.On : VSyncMode.Off;
            game.Run();
        }
    }
}