using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using TTITCraft.Data;
using TTITCraft.WorldRelated;

namespace TTITCraft.Renderers.ChunkRenderer;

public static class ChunkRenderer
{
    public static int VertexPositionLocation { get; private set; }
    public static int TexCoordLocation { get; private set; }
    public static int ChunkPositionLocation { get; private set; }
    public static int ViewLocation { get; private set; }
    public static int ProjectionLocation { get; private set; }
    
    public static void OnLoad()
    {
        VertexPositionLocation = GL.GetAttribLocation(ShaderLibrary.TerrainProgram, "aPosition");
        TexCoordLocation       = GL.GetAttribLocation(ShaderLibrary.TerrainProgram, "aTexCoord");
        
        ChunkPositionLocation = GL.GetUniformLocation(ShaderLibrary.TerrainProgram, "chunkPosition");
        ViewLocation          = GL.GetUniformLocation(ShaderLibrary.TerrainProgram, "view");
        ProjectionLocation    = GL.GetUniformLocation(ShaderLibrary.TerrainProgram, "projection");
        
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, TextureLibrary.TerrainTextureHandle);
    }
    
    public static void OnUnload(World world)
    {
        GL.BindVertexArray(0);
        GL.UseProgram(0);

        foreach (Chunk chunk in world.Chunks.Values)
        {
            chunk.UnloadMesh();
        }
    }

    public static void OnRender(World world, Camera camera)
    {
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, TextureLibrary.TerrainTextureHandle);

        GL.UseProgram(ShaderLibrary.TerrainProgram);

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