using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using TTITCraft.Data;
using TTITCraft.Renderers;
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

    Camera _camera = new Camera();
    Vector3 _rot = Vector3.Zero;
    public void Update(float deltaTime)
    {
        if (Game.Instance.KeyboardState.IsKeyPressed(Keys.Space))
        {
            Console.WriteLine(TextureLibrary.TerrainTextureHandle);
        }
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Left)) _rot.Y -= 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Right)) _rot.Y += 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Up)) _rot.X += 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Down)) _rot.X -= 2.5f * deltaTime;
        
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.W)) _camera.Position.Z += 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.S)) _camera.Position.Z -= 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.A)) _camera.Position.X -= 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.D)) _camera.Position.X += 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Q)) _camera.Position.Y -= 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.E)) _camera.Position.Y += 2.5f * deltaTime;
        //Vector3 cameraRot = new Vector3(Random.Shared.NextSingle() * (float.Pi * 2f), Random.Shared.NextSingle() * (float.Pi * 2f), Random.Shared.NextSingle() * (float.Pi * 2f));
        _camera.Rotation = _rot;
    }

    public void Draw(float deltaTime)
    {
        
    }
}