using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;

namespace TTITCraft.GameStates;

public class GameplayState : IGameState
{
    public void EnterState()
    {
        
    }

    public void ExitState()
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