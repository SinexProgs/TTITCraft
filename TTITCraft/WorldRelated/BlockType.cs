using System.Runtime.CompilerServices;
using TTITCraft.Renderers;
using TTITCraft.Renderers.ChunkRenderer;

namespace TTITCraft.WorldRelated;

public enum BlockType : byte
{
    Air, Dirt, Grass, Stone, Cobblestone, Log, Leaves
}

public static class BlockTypeExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FaceUV GetFaceUV(this BlockType blockType, Chunk.FaceDirection faceDirection)
    {
        //return TerrainTextureUtils.GetBlockFaceUV(7);
        //return TerrainTextureUtils.GetBlockFaceUV(8 + (int)faceDirection, true);
        switch (blockType)
        {
            case BlockType.Dirt:
                return TerrainTextureUtils.GetBlockFaceUV(2, true);
            case BlockType.Grass:
                switch (faceDirection)
                {
                    case Chunk.FaceDirection.Left:
                    case Chunk.FaceDirection.Right:
                    case Chunk.FaceDirection.Back:
                    case Chunk.FaceDirection.Front:
                        return TerrainTextureUtils.GetBlockFaceUV(1);
                    case Chunk.FaceDirection.Down:
                        return TerrainTextureUtils.GetBlockFaceUV(2, true);
                    case Chunk.FaceDirection.Up:
                        return TerrainTextureUtils.GetBlockFaceUV(0, true);
                }
                break;
            case BlockType.Stone:
                return TerrainTextureUtils.GetBlockFaceUV(4, true);
            case BlockType.Cobblestone:
                return TerrainTextureUtils.GetBlockFaceUV(3, true);
            case BlockType.Log:
                break;
            case BlockType.Leaves:
                break;
        }

        return default;
    }
}