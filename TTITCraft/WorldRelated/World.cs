using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using OpenTK.Mathematics;

namespace TTITCraft.WorldRelated;

[Serializable]
public class World(int seed)
{
    public int Seed { get; private set; } = seed;
    public Dictionary<Vector2i, Chunk> Chunks { get; private set; } = new();
    public Vector3 PlayerPosition { get; private set; }

    public World() : this(Environment.TickCount) {}

    public BlockType GetBlock(int x, int y, int z)
    {
        Vector2i chunkIndex = WorldUtils.GetChunkIndex(x, y);
        
        if (Chunks.TryGetValue(chunkIndex, out var chunk))
            return chunk[WorldUtils.GetChunkRelativePosition(chunkIndex, x, y, z)];

        return BlockType.Air;
    }
    public void SetBlock(int x, int y, int z, BlockType block)
    {
        Vector2i chunkIndex = WorldUtils.GetChunkIndex(x, y);
        Vector3i relativePos = WorldUtils.GetChunkRelativePosition(chunkIndex, x, y, z);

        var chunk = CollectionsMarshal.GetValueRefOrAddDefault(Chunks, chunkIndex, out _);
        chunk[relativePos] = block;
    }
}