using OpenTK.Graphics.OpenGL4;
using StbImageSharp;

namespace TTITCraft.Data;

public static class TextureLibrary
{
    private const string TerrainAtlasName = "TerrainAtlas.png";

    public static readonly int TerrainTextureHandle;

    static TextureLibrary()
    {
        Console.WriteLine("Loading textures...");
        LoadTexture(Path.Combine(DataManager.TexturesFolderPath, TerrainAtlasName), out TerrainTextureHandle);
    }

    private static void LoadTexture(string path, out int handle)
    {
        handle = GL.GenTexture();
        
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, handle);
        StbImage.stbi_set_flip_vertically_on_load(1);
        
        using (Stream stream = File.OpenRead(path))
        {
            var image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, image.Width, image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
        }
        
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
    }
}