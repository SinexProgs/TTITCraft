using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using TTITCraft.Data;
using TTITCraft.WorldRelated;

namespace TTITCraft.Renderers;

public static class ChunkRenderer
{
    private static int _vertexShader;
    private static int _fragmentShader;
    private static int _shaderProgram;

    private static int _positionLocation;
    private static int _viewLocation;
    private static int _projectionLocation;
    
    public static void OnLoad()
    {
        _vertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(_vertexShader, ShaderLibrary.TerrainVert);
        GL.CompileShader(_vertexShader);

        _fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(_fragmentShader, ShaderLibrary.TerrainFrag);
        GL.CompileShader(_fragmentShader);

        _shaderProgram = GL.CreateProgram();
        GL.AttachShader(_shaderProgram, _vertexShader);
        GL.AttachShader(_shaderProgram, _fragmentShader);
        GL.LinkProgram(_shaderProgram);
        
        var positionLocation = GL.GetAttribLocation(_shaderProgram, "aPosition");
        GL.EnableVertexAttribArray(positionLocation);
        GL.VertexAttribPointer(positionLocation, 3, VertexAttribPointerType.Short, false, ChunkVertex.Size, 0);
        
        var texCoordLocation = GL.GetAttribLocation(_shaderProgram, "aTexCoord");
        GL.EnableVertexAttribArray(texCoordLocation);
        GL.VertexAttribPointer(texCoordLocation, 2, VertexAttribPointerType.Float, false, ChunkVertex.Size, ChunkVertex.PositionSize);
        
        _positionLocation = GL.GetUniformLocation(_shaderProgram, "chunkPosition");
        _viewLocation = GL.GetUniformLocation(_shaderProgram, "view");
        _projectionLocation = GL.GetUniformLocation(_shaderProgram, "projection");
        
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, TextureLibrary.TerrainTextureHandle);
    }
    
    public static void OnUnload(World world)
    {
        GL.BindVertexArray(0);
        GL.UseProgram(0);
        GL.DeleteProgram(_shaderProgram);
        GL.DeleteShader(_fragmentShader);
        GL.DeleteShader(_vertexShader);

        foreach (Chunk chunk in world.Chunks.Values)
        {
            chunk.UnloadMesh();
        }
    }

    public static void OnRender(World world, Camera camera)
    {
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, TextureLibrary.TerrainTextureHandle);

        var viewMatrix       = camera.GetViewMatrix();
        var projectionMatrix = camera.GetProjectionMatrix();
        
        GL.UniformMatrix4(_viewLocation, true, ref viewMatrix);
        GL.UniformMatrix4(_projectionLocation, true, ref projectionMatrix);

        GL.Enable(EnableCap.CullFace);
        GL.FrontFace(FrontFaceDirection.Ccw);
        GL.CullFace(CullFaceMode.Back);
        
        GL.Enable(EnableCap.DepthTest);
        
        GL.UseProgram(_shaderProgram);
        
        foreach (var chunk in world.Chunks)
        {
            chunk.Value.RenderMesh(chunk.Key, _positionLocation);
        }
    }
}