using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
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
        Console.Write(1f / deltaTime);
        Console.Write(" FPS \r");
    }

    public void Draw(float deltaTime)
    {
        GL.Clear(ClearBufferMask.ColorBufferBit);
        
        GL.DrawArrays(PrimitiveType.Triangles, 0, 4);
    }
}