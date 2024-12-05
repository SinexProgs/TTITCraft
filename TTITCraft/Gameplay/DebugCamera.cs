using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using TTITCraft.Renderers;
using TTITCraft.Renderers.ChunkRenderer;
using TTITCraft.Utils;

namespace TTITCraft.Gameplay;

public class DebugCamera(Game game, Vector3 position, Vector3 rotation)
{
    private readonly Camera  _camera   = new(position, rotation);
    private          Vector3 _rotation = rotation;

    public Camera Camera => _camera;

    public void Update(float deltaTime)
    {
        const float sensetivity = 1f / 10f;
        const float yAngleLimit = 89.9f * MathUtils.Deg2Rad;

        KeyboardState keyboardState = game.KeyboardState;
        
        /*if (keyboardState.IsKeyDown(Keys.Left))  _rotation.Y -= 2.5f * deltaTime;
        if (keyboardState.IsKeyDown(Keys.Right)) _rotation.Y += 2.5f * deltaTime;
        if (keyboardState.IsKeyDown(Keys.Up))    _rotation.X -= 2.5f * deltaTime;
        if (keyboardState.IsKeyDown(Keys.Down))  _rotation.X += 2.5f * deltaTime;*/
        
        Vector2 lookVector = game.MouseState.Delta;
        
        _rotation.Y = (_rotation.Y + lookVector.X * (sensetivity * MathUtils.Deg2Rad)) % MathF.Tau;
        _rotation.X = Math.Clamp(_rotation.X + lookVector.Y * (sensetivity * MathUtils.Deg2Rad), -yAngleLimit, yAngleLimit);
        
        if (keyboardState.IsKeyDown(Keys.W)) _camera.Position   -= _camera.Front * 2.5f * deltaTime;
        if (keyboardState.IsKeyDown(Keys.S)) _camera.Position   += _camera.Front * 2.5f * deltaTime;
        if (keyboardState.IsKeyDown(Keys.A)) _camera.Position   += _camera.Right * 2.5f * deltaTime;
        if (keyboardState.IsKeyDown(Keys.D)) _camera.Position   -= _camera.Right * 2.5f * deltaTime;
        if (keyboardState.IsKeyDown(Keys.Q)) _camera.Position.Y -= 2.5f * deltaTime;
        if (keyboardState.IsKeyDown(Keys.E)) _camera.Position.Y += 2.5f * deltaTime;
        
        _camera.Rotation = _rotation;
    }
}