using System.Runtime.CompilerServices;
using System.Text.Json;
using OpenTK.Mathematics;

namespace TTITCraft.WorldRelated;

public static class WorldUtils
{
    public const int ChunkWidth = 16;
    public const int ChunkDepth = 16;
    public const int ChunkHeight = 256;

    public const int ChunkDrawDistance = 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2i GetChunkIndex(int x, int y)
    {
        return new Vector2i(x / ChunkWidth, y / ChunkDepth);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2i GetChunkPosition(Vector2i chunkIndex)
    {
        return new Vector2i(chunkIndex.X * ChunkWidth, chunkIndex.Y * ChunkDepth);
    }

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

    public static string SerializeWorld(World world)
    {
        return JsonSerializer.Serialize(world, new JsonSerializerOptions(JsonSerializerOptions.Default) { WriteIndented = true } );
    }
}