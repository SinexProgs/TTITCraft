using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using OpenTK.Mathematics;

namespace TTITCraft.World;

[Serializable]
public class World(int seed)
{
    public int Seed { get; private set; } = seed;
    public ConcurrentDictionary<Vector2i, Chunk> Chunks { get; private set; } = new();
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

        Chunks.AddOrUpdate<(Vector3i pos, BlockType block)>(
            chunkIndex,
            CreateChunk,
            UpdateChunk,
            (relativePos, block));
        
        static Chunk CreateChunk(Vector2i i, (Vector3i pos, BlockType block) data)
        {
            return new Chunk { [data.pos] = data.block };
        }
        static Chunk UpdateChunk(Vector2i i, Chunk chunk, (Vector3i pos, BlockType block) data)
        {
            chunk[data.pos] = data.block;
            return chunk;
        }
    }
}