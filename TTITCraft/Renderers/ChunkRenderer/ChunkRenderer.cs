using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using TTITCraft.Data;
using TTITCraft.WorldRelated;

namespace TTITCraft.Renderers.ChunkRenderer;

public static class ChunkRenderer
{
    private static int _vertexShader;
    private static int _fragmentShader;
    private static int _shaderProgram;

    public static int VertexPositionLocation { get; private set; }
    public static int TexCoordLocation { get; private set; }
    public static int ChunkPositionLocation { get; private set; }
    public static int ViewLocation { get; private set; }
    public static int ProjectionLocation { get; private set; }
    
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
        
        GL.DetachShader(_shaderProgram, _vertexShader);
        GL.DetachShader(_shaderProgram, _fragmentShader);
        GL.DeleteShader(_vertexShader);
        GL.DeleteShader(_fragmentShader);
        
        VertexPositionLocation = GL.GetAttribLocation(_shaderProgram, "aPosition");
        TexCoordLocation       = GL.GetAttribLocation(_shaderProgram, "aTexCoord");
        
        ChunkPositionLocation = GL.GetUniformLocation(_shaderProgram, "chunkPosition");
        ViewLocation          = GL.GetUniformLocation(_shaderProgram, "view");
        ProjectionLocation    = GL.GetUniformLocation(_shaderProgram, "projection");
        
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
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, TextureLibrary.TerrainTextureHandle);

        GL.UseProgram(_shaderProgram);

        var viewMatrix       = camera.GetViewMatrix();
        var projectionMatrix = camera.GetProjectionMatrix();
        
        foreach (KeyValuePair<Vector2i, Chunk> chunk in world.Chunks)
        {
            GL.UniformMatrix4(ViewLocation, true, ref viewMatrix);
            GL.UniformMatrix4(ProjectionLocation, true, ref projectionMatrix);

            GL.Enable(EnableCap.CullFace);
            GL.FrontFace(FrontFaceDirection.Ccw);
            GL.CullFace(CullFaceMode.Back);
            
            GL.Enable(EnableCap.DepthTest);
            
            chunk.Value.RenderMesh(chunk.Key);
        }
    }
}