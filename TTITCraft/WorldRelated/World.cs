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

    public BlockType GetBlock(Vector3i position) => GetBlock(position.X, position.Y, position.Z);
    public BlockType GetBlock(int x, int y, int z)
    {
        Vector2i chunkIndex = WorldUtils.GetChunkIndex(x, z);
        
        if (Chunks.TryGetValue(chunkIndex, out Chunk chunk))
            return chunk.GetBlock(WorldUtils.GetChunkRelativePosition(chunkIndex, x, y, z));

        return BlockType.Air;
    }
    public (Vector2i index, Chunk chunk) SetBlock(Vector3i position, BlockType block, bool regenerateChunk = true) =>
        SetBlock(position.X, position.Y, position.Z, block, regenerateChunk);
    public (Vector2i index, Chunk chunk) SetBlock(int x, int y, int z, BlockType block, bool regenerateChunk = true)
    {
        Vector2i chunkIndex = WorldUtils.GetChunkIndex(x, z);
        Vector3i relativePos = WorldUtils.GetChunkRelativePosition(chunkIndex, x, y, z);

        if (Chunks.TryGetValue(chunkIndex, out Chunk chunk))
        {
            chunk.SetBlock(relativePos, block);
            if (regenerateChunk) chunk.GenerateMeshData(chunkIndex);
            return (chunkIndex, chunk);
        }
        else
        {
            var newChunk = new Chunk();
            newChunk.SetBlock(relativePos, block);
            Chunks.Add(chunkIndex, newChunk);
            return (chunkIndex, newChunk);
        }
    }
}