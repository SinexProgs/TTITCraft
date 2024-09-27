namespace TTITCraft.Renderers;

public static class ShaderLibrary
{
    private const string FragmentExtension = ".frag";
    private const string VertexExtension = ".vert";
    
    private const string TerrainShader = "terrain";
    
    public static readonly string TerrainFrag;
    public static readonly string TerrainVert;
    
    static ShaderLibrary()
    {
        Console.WriteLine("Loading shaders...");
        var terrainShaderPath = Path.Combine(DataManager.ShadersFolderPath, TerrainShader);
        TerrainFrag = File.ReadAllText(terrainShaderPath + FragmentExtension);
        TerrainVert = File.ReadAllText(terrainShaderPath + VertexExtension);
    }
}