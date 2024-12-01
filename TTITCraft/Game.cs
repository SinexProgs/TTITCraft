using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using TTITCraft.Data;
using TTITCraft.GameStates;
using TTITCraft.Renderers;
using TTITCraft.Renderers.ChunkRenderer;

namespace TTITCraft;

public class Game : GameWindow
{
    public static Game Instance { get; private set; }
    
    public IGameState GameState { get; private set; }
    public float Time { get; private set; }
    public float GlobalTime { get; private set; }
    public bool Paused { get; set; }
    public float CurrentAspectRatio { get; private set; }
    
    public Game(int width, int height, string title, IGameState gameState)
        : base(GameWindowSettings.Default, new NativeWindowSettings { Flags = ContextFlags.ForwardCompatible })
    {
        Title = title;
        Size = new Vector2i(width, height);
        GameState = gameState;
        Instance = this;
    }

    public void SwitchGameState(IGameState gameState)
    {
        GameState.ExitState(this, gameState);
        gameState.EnterState(this, GameState);
        GameState = gameState;
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        
        GL.ClearColor(0f, 0.5f, 0.5f, 1f);
        GL.ClearDepth(1f);
        
        ChunkRenderer.OnLoad();
        LineRenderer.OnLoad();
        
        GameState.EnterState(this, GameState);
    }
    
    protected override void OnUnload()
    {
        GameState.Unload();
        LineRenderer.OnUnload();
        
        ShaderLibrary.UnloadShaders();
        
        base.OnUnload();
    }
    
    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e);
        
        float deltaTime = (float)e.Time;
        
        GlobalTime += deltaTime;
        GameState.GlobalUpdate(deltaTime);
        
        if (Paused) return;
        
        Time += deltaTime;
        GameState.Update(deltaTime);
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        
        GameState.Render((float)e.Time);
        
        SwapBuffers();
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
    {
        base.OnFramebufferResize(e);
        CurrentAspectRatio = e.Width / (float)e.Height;
        GL.Viewport(0, 0, e.Width, e.Height);
    }
}