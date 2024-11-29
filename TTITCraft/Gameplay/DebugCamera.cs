using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using TTITCraft.Renderers;

namespace TTITCraft.Gameplay;

public class DebugCamera(Vector3 position, Vector3 rotation)
{
    private readonly Camera  _camera   = new(position, rotation);
    private          Vector3 _rotation = rotation;

    private void Update(float deltaTime)
    {
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Left))  _rotation.Y -= 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Right)) _rotation.Y += 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Up))    _rotation.X += 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Down))  _rotation.X -= 2.5f * deltaTime;
        
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.W)) _camera.Position   += _camera.Front * 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.S)) _camera.Position   -= _camera.Front * 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.A)) _camera.Position   -= _camera.Right * 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.D)) _camera.Position   += _camera.Right * 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Q)) _camera.Position.Y -= 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.E)) _camera.Position.Y += 2.5f * deltaTime;
        
        _camera.Rotation = _rotation;
    }
}