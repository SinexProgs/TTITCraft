namespace TTITCraft.Renderers;

public static class ShaderLibrary
{
    public static readonly string TerrainFrag;
    public static readonly string TerrainVert;

    private const string ShadersFolder = "Shaders";
    private const string FragmentExtension = ".frag";
    private const string VertexExtension = ".vert";
    
    private const string TerrainShader = "terrain";
    
    static ShaderLibrary()
    {
        var terrainShaderPath = Path.Combine(ShadersFolder, TerrainShader);
        TerrainFrag = File.ReadAllText(terrainShaderPath + FragmentExtension);
        TerrainVert = File.ReadAllText(terrainShaderPath + VertexExtension);
    }
}