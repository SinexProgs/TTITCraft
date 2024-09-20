using System.Runtime.CompilerServices;
using OpenTK.Mathematics;

namespace TTITCraft.World;

public static class WorldUtils
{
    public const int ChunkWidth = 8;
    public const int ChunkDepth = 8;
    public const int ChunkHeight = 256;

    public const int ChunkDrawDistance = 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2i GetChunkIndex(int x, int y) => new(x / ChunkWidth, y / ChunkDepth);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3i GetChunkRelativePosition(int x, int y, int z)
    {
        return new Vector3i(x % ChunkWidth, y % ChunkDepth, z);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3i GetChunkRelativePosition(Vector2i chunkIndex, int x, int y, int z)
    {
        return new Vector3i(x - chunkIndex.X * ChunkWidth, y - chunkIndex.Y * ChunkDepth, z);
    }
}