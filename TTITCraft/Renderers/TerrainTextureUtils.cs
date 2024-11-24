using TTITCraft.WorldRelated;

namespace TTITCraft.Renderers;

public static class TerrainTextureUtils
{
    private const int AtlasWidth  = 256;
    private const int AtlasHeight = 256;
    
    private const int TextureWidth  = 32;
    private const int TextureHeight = 32;
    
    private const int TextureCountX = AtlasWidth  / TextureWidth;
    private const int TextureCountY = AtlasHeight / TextureHeight;
    
    private const float TextureUSize = (float)TextureWidth  / AtlasWidth;
    private const float TextureVSize = (float)TextureHeight / AtlasHeight;

    public static (ChunkUVType u, ChunkUVType v) GetBlockUV(int textureIndex, int xOffset, int yOffset)
    {
        int x = (textureIndex % TextureCountX) + xOffset;
        int y = (textureIndex / TextureCountX) + yOffset;
        
        return ( x * TextureUSize, 1f - y * TextureVSize);
    }
}