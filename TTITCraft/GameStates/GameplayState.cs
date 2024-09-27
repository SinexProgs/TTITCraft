using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using TTITCraft.Data;
using TTITCraft.WorldRelated;

namespace TTITCraft.GameStates;

public class GameplayState : IGameState
{
    private World _currentWorld;
    
    public void EnterState(IGameState previousState)
    {
        
    }

    public void ExitState(IGameState nextState)
    {
        
    }

    public void GlobalUpdate(float deltaTime)
    {
        
    }

    public void Update(float deltaTime)
    {
        if (Game.Instance.KeyboardState.IsKeyPressed(Keys.Space))
        {
            Console.WriteLine(TextureLibrary.TerrainTextureHandle);
        }
    }

    public void Draw(float deltaTime)
    {
        
    }
}