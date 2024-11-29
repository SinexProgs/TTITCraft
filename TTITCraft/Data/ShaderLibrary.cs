namespace TTITCraft.Renderers;

public static class ShaderLibrary
{
    private const string FragmentExtension = ".frag";
    private const string VertexExtension = ".vert";
    
    private const string TerrainShader = "terrain";
    private const string LineShader = "line";
    
    public static readonly string TerrainFrag, TerrainVert;
    public static readonly string LineFrag, LineVert;
    
    static ShaderLibrary()
    {
        Console.WriteLine("Loading shaders...");
        
        string terrainShaderPath = Path.Combine(DataManager.ShadersFolderPath, TerrainShader);
        TerrainFrag = File.ReadAllText(terrainShaderPath + FragmentExtension);
        TerrainVert = File.ReadAllText(terrainShaderPath + VertexExtension);
        
        string lineShaderPath = Path.Combine(DataManager.ShadersFolderPath, LineShader);
        LineFrag = File.ReadAllText(lineShaderPath + FragmentExtension);
        LineVert = File.ReadAllText(lineShaderPath + VertexExtension);
    }
}