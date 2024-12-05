using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using TTITCraft.Data;
using TTITCraft.Gameplay;
using TTITCraft.Renderers;
using TTITCraft.Renderers.ChunkRenderer;
using TTITCraft.Utils;
using TTITCraft.WorldRelated;

namespace TTITCraft.GameStates;

public class GameplayState : IGameState
{
    private Game _game;
    private World _currentWorld = new World();
    private Player _currentPlayer;
    private DebugCamera _debugCamera;

    private bool _useDebugCamera = true;
    
    public void EnterState(Game game, IGameState previousState)
    {
        _game          = game;
        _currentPlayer = new Player(game, _currentWorld, new Vector3(8, 16, 8));
        _debugCamera   = new DebugCamera(game, new Vector3(8, 80, 8), Vector3.Zero);
        
        _currentWorld.TestWorldGen.InitCLI(_currentWorld);
        
        //_currentWorld.SetBlock(2, 2, 2, BlockType.Dirt);
        //for (int x = -WorldUtils.ChunkWidth; x < WorldUtils.ChunkWidth * 2; x++)
        //for (int y = 0; y <= 4; y++)
        //for (int z = -WorldUtils.ChunkDepth; z < WorldUtils.ChunkDepth * 2; z++)
        /*for (int x = 0; x < WorldUtils.ChunkWidth; x++)
        for (int z = 0; z < WorldUtils.ChunkDepth; z++)
        {
            int height = (int)MathF.Round(4f + (MathF.Sin(x * MathF.PI / 6f) * MathF.Sin(z * MathF.PI / 6f)) * 2f);
            for (int y = 0; y <= height; y++)
            {
                BlockType block = y == height ? BlockType.Grass : BlockType.Dirt;
                _currentWorld.SetBlock(x, y, z, block);
            }
        }*/
        for (int x = -3; x < 4; x++)
        for (int y = -3; y < 4; y++)
        {
            var newChunk = new Chunk();
            newChunk.GenerateBlockData(new Vector2i(x, y), true, _currentWorld.TestWorldGen);
            _currentWorld.Chunks.Add(new Vector2i(x, y), newChunk);
        }
        _game.CursorState = CursorState.Grabbed;
    }

    public void ExitState(Game game, IGameState nextState)
    {
        
    }

    public void GlobalUpdate(float deltaTime)
    {
        
    }

    private float _timeScale = 1f;
    public void Update(float deltaTime)
    {
        _currentWorld.TestWorldGen.UpdateCLI(_game.KeyboardState, deltaTime);
        
        if (_game.KeyboardState.IsKeyPressed(Keys.D1)) _useDebugCamera ^= true;
        if (_game.KeyboardState.IsKeyPressed(Keys.Z))  _timeScale      =  _timeScale == 1f ? 0.25f : 1f;
        
        deltaTime = MathF.Min(deltaTime, 0.3f) * _timeScale;
            
        if (_game.KeyboardState.IsKeyPressed(Keys.R))
        {
            _currentPlayer.Position = new Vector3(8, 16, 8);
            _debugCamera.Camera.Position = new Vector3(8, 80, 8);
        }
        
        if (_useDebugCamera)
            _debugCamera.Update(deltaTime);
        else
            _currentPlayer.Update(deltaTime);
            
            
        if (Game.Instance.KeyboardState.IsKeyPressed(Keys.Space))
        {
            _currentWorld.SetBlock(Random.Shared.Next(-WorldUtils.ChunkWidth, WorldUtils.ChunkWidth * 2),
                Random.Shared.Next(0, 16), Random.Shared.Next(-WorldUtils.ChunkDepth, WorldUtils.ChunkDepth * 2),
                (BlockType)Random.Shared.Next(0, 5)).GenerateMeshData();
        }
        if (Game.Instance.KeyboardState.IsKeyPressed(Keys.X))
        {
            _currentWorld.SetBlock(Random.Shared.Next(0, WorldUtils.ChunkWidth), Random.Shared.Next(0, 16),
                Random.Shared.Next(0, WorldUtils.ChunkDepth), (BlockType)Random.Shared.Next(0, 5)).GenerateMeshData();
        }
    }

    
    public void Render(float deltaTime)
    {
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        
        Camera curCamera = _useDebugCamera ? _debugCamera.Camera : _currentPlayer.Camera;
        
        ChunkRenderer.OnRender(_currentWorld, curCamera);

        Vector3 axesPos = curCamera.Position + -curCamera.Front * 3f;
        LineRenderer.DrawRay(curCamera, axesPos, Vector3.UnitX, Color4.Red,  false);
        LineRenderer.DrawRay(curCamera, axesPos, Vector3.UnitY, Color4.Lime, false);
        LineRenderer.DrawRay(curCamera, axesPos, Vector3.UnitZ, Color4.Blue, false);
        
        _currentPlayer.DrawBox();
    }

    public void Unload()
    {
        ChunkRenderer.OnUnload(_currentWorld);

        _game.CursorState = CursorState.Normal;
    }
}