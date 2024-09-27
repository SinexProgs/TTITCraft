using OpenTK.Graphics.OpenGL4;

namespace TTITCraft;

public static class DataManager
{
    public const string DataFolder = "Data";
    
    public const string ShadersFolder = "Shaders";
    public const string TexturesFolder = "Textures";
    
    public static readonly string ShadersFolderPath = Path.Combine(DataFolder, ShadersFolder);
    public static readonly string TexturesFolderPath = Path.Combine(DataFolder, TexturesFolder);
}