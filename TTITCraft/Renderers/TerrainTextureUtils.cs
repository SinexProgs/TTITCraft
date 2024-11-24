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

    public static FaceUV GetBlockFaceUV(int textureIndex, bool randomRotation = false)
    {
        const float bleedFixOffset = 1f / 16384f;
        const float uSizeBleedFixed = TextureUSize - bleedFixOffset;
        const float vSizeBleedFixed = TextureVSize - bleedFixOffset;
        
        float x =      (textureIndex % TextureCountX) * TextureUSize;
        float y = 1f - (textureIndex / TextureCountX) * TextureVSize;
        
        return new FaceUV
        {                                                       // Y operations are flipped deliberately (-'es and variables used)
            UV00 = new ChunkVertex.UV(x + bleedFixOffset,  y - vSizeBleedFixed),
            UV01 = new ChunkVertex.UV(x + bleedFixOffset,  y - bleedFixOffset),
            UV10 = new ChunkVertex.UV(x + uSizeBleedFixed, y - vSizeBleedFixed),
            UV11 = new ChunkVertex.UV(x + uSizeBleedFixed, y - bleedFixOffset),
            RandomRotation = randomRotation
        };
    }
}