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
    private World _currentWorld = new World();
    
    public void EnterState(IGameState previousState)
    {
        _currentWorld.SetBlock(2, 2, 2, BlockType.Dirt);
        foreach (KeyValuePair<Vector2i, Chunk> chunk in _currentWorld.Chunks)
        {
            chunk.Value.GenerateMeshData(chunk.Key);
        }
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
            _currentWorld.SetBlock(Random.Shared.Next(-WorldUtils.ChunkWidth, WorldUtils.ChunkWidth * 2),
                Random.Shared.Next(0, 4), Random.Shared.Next(-WorldUtils.ChunkDepth, WorldUtils.ChunkDepth * 2),
                (BlockType)Random.Shared.Next(0, 5));
            foreach (KeyValuePair<Vector2i, Chunk> chunk in _currentWorld.Chunks)
            {
                chunk.Value.GenerateMeshData(chunk.Key);
            }
        }
        if (Game.Instance.KeyboardState.IsKeyPressed(Keys.X))
        {
            _currentWorld.SetBlock(Random.Shared.Next(0, WorldUtils.ChunkWidth), Random.Shared.Next(0, 4),
                Random.Shared.Next(0, WorldUtils.ChunkDepth), (BlockType)Random.Shared.Next(0, 5));
            foreach (KeyValuePair<Vector2i, Chunk> chunk in _currentWorld.Chunks)
            {
                chunk.Value.GenerateMeshData(chunk.Key);
            }
        }
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Left)) _rot.Y -= 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Right)) _rot.Y += 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Up)) _rot.X += 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Down)) _rot.X -= 2.5f * deltaTime;
        
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.W)) _camera.Position   += _camera.Front * 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.S)) _camera.Position   -= _camera.Front * 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.A)) _camera.Position   -= _camera.Right * 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.D)) _camera.Position   += _camera.Right * 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.Q)) _camera.Position.Y -= 2.5f * deltaTime;
        if (Game.Instance.KeyboardState.IsKeyDown(Keys.E)) _camera.Position.Y += 2.5f * deltaTime;
        //Vector3 cameraRot = new Vector3(Random.Shared.NextSingle() * (float.Pi * 2f), Random.Shared.NextSingle() * (float.Pi * 2f), Random.Shared.NextSingle() * (float.Pi * 2f));
        _camera.Rotation = _rot;
    }

    public void Render(float deltaTime)
    {
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        
        ChunkRenderer.OnRender(_currentWorld, _camera);
    }

    public void Unload()
    {
        ChunkRenderer.OnUnload(_currentWorld);
    }
}