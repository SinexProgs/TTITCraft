using System.Runtime.CompilerServices;
using OpenTK.Mathematics;

namespace TTITCraft.WorldRelated;

[Serializable, InlineArray(WorldUtils.ChunkWidth * WorldUtils.ChunkHeight * WorldUtils.ChunkDepth)]
public partial struct Chunk
{
    private BlockType _block;

    public BlockType this[int x, int y, int z]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => this[x + y * WorldUtils.ChunkWidth + z * (WorldUtils.ChunkWidth * WorldUtils.ChunkDepth)];
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => this[x + y * WorldUtils.ChunkWidth + z * (WorldUtils.ChunkWidth * WorldUtils.ChunkDepth)] = value;
    }
    public BlockType this[Vector3i position]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => this[position.X + position.Y * WorldUtils.ChunkWidth + position.Z * (WorldUtils.ChunkWidth * WorldUtils.ChunkDepth)];
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => this[position.X + position.Y * WorldUtils.ChunkWidth + position.Z * (WorldUtils.ChunkWidth * WorldUtils.ChunkDepth)] = value;
    }
}

public partial struct Chunk
{
    
}