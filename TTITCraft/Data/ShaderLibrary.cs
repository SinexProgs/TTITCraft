using OpenTK.Graphics.OpenGL4;

namespace TTITCraft.Data;

public static class ShaderLibrary
{
    private const string FragmentExtension = ".frag";
    private const string VertexExtension = ".vert";
    
    private const string TerrainShader = "terrain";
    private const string LineShader = "line";
    
    public static readonly int TerrainProgram;
    public static readonly int LineProgram;
    
    static ShaderLibrary()
    {
        Console.WriteLine("Loading shaders...");

        LoadShader(Path.Combine(DataManager.ShadersFolderPath, TerrainShader), out TerrainProgram);
        LoadShader(Path.Combine(DataManager.ShadersFolderPath, LineShader),    out LineProgram);
    }

    private static void LoadShader(string path, out int program)
    {
        int vertexShader   = CompileShader(ShaderType.VertexShader,   path + VertexExtension);
        int fragmentShader = CompileShader(ShaderType.FragmentShader, path + FragmentExtension);

        program = GL.CreateProgram();
        GL.AttachShader(program, vertexShader);
        GL.AttachShader(program, fragmentShader);
        GL.LinkProgram(program);
        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int code);
        if (code != (int)All.True)
        {
            throw new Exception($"Program({program}) linking error:\n{GL.GetProgramInfoLog(program)}");
        }
        
        GL.DetachShader(program, vertexShader);
        GL.DetachShader(program, fragmentShader);
        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);
    }

    private static int CompileShader(ShaderType type, string path)
    {
        Console.WriteLine($"Compiling {Path.GetFileName(path)}...");
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, File.ReadAllText(path));
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int code);
        if (code != (int)All.True)
        {
            throw new Exception($"Shader({shader}) compiling error:\n{GL.GetShaderInfoLog(shader)}");
        }
        return shader;
    }

    public static void UnloadShaders()
    {
        GL.DeleteProgram(TerrainProgram);
        GL.DeleteProgram(LineProgram);
    }
}