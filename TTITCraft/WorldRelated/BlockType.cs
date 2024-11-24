using System.Runtime.CompilerServices;
using TTITCraft.Renderers;

namespace TTITCraft.WorldRelated;

public enum BlockType : byte
{
    Air, Dirt, Grass, Stone, Log, Leaves
}

public static class BlockTypeExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (ChunkUVType u, ChunkUVType v) GetFaceUV(this BlockType blockType, int uOffset, int vOffset, 
                                                                Chunk.FaceDirection faceDirection)
    {
        switch (blockType)
        {
            case BlockType.Dirt:
                switch (faceDirection)
                {
                    case Chunk.FaceDirection.Left:
                    case Chunk.FaceDirection.Right:
                    case Chunk.FaceDirection.Back:
                    case Chunk.FaceDirection.Front:
                        return TerrainTextureUtils.GetBlockUV(1, uOffset, vOffset);
                    case Chunk.FaceDirection.Down:
                        return TerrainTextureUtils.GetBlockUV(2, uOffset, vOffset);
                    case Chunk.FaceDirection.Up:
                        return TerrainTextureUtils.GetBlockUV(0, uOffset, vOffset);
                }
                break;
            case BlockType.Grass:
                break;
            case BlockType.Stone:
                break;
            case BlockType.Log:
                break;
            case BlockType.Leaves:
                break;
        }

        return default;
    }
}