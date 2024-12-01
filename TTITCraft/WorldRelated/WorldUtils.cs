using System.Runtime.CompilerServices;
using System.Text.Json;
using OpenTK.Mathematics;
using TTITCraft.Utils;

namespace TTITCraft.WorldRelated;

public static class WorldUtils
{
    public const int ChunkWidth = 16;
    public const int ChunkDepth = 16;
    public const int ChunkHeight = 256;

    public const int ChunkDrawDistance = 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2i GetChunkIndex(int x, int z)
    {
        return new Vector2i(MathUtils.FloorDivide(x, ChunkWidth), MathUtils.FloorDivide(z, ChunkDepth));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2i GetChunkPosition(Vector2i chunkIndex)
    {
        return new Vector2i(chunkIndex.X * ChunkWidth, chunkIndex.Y * ChunkDepth);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3i GetChunkRelativePosition(int x, int y, int z)
    {
        return new Vector3i(x % ChunkWidth, y, z % ChunkDepth);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3i GetChunkRelativePosition(Vector2i chunkIndex, int x, int y, int z)
    {
        return new Vector3i(x - chunkIndex.X * ChunkWidth, y, z - chunkIndex.Y * ChunkDepth);
    }
    
    public static void GenerateMeshData(this (Vector2i index, Chunk chunk) tuple)
    {
        tuple.chunk.GenerateMeshData(tuple.index);
    }

    public static string SerializeWorld(World world)
    {
        return JsonSerializer.Serialize(world, new JsonSerializerOptions(JsonSerializerOptions.Default) { WriteIndented = true } );
    }
}