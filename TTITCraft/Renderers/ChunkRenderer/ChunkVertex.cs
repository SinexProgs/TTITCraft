using System.Runtime.InteropServices;

namespace TTITCraft.Renderers.ChunkRenderer;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ChunkVertex(ChunkPosType x, ChunkPosType y, ChunkPosType z, ChunkUVType u, ChunkUVType v)
{
    public const int PositionSize = sizeof(ChunkPosType) * 3;
    public const int UVSize       = sizeof(ChunkUVType)  * 2;
    public const int Size         = PositionSize + UVSize;
    
    public ChunkPosType X = x;
    public ChunkPosType Y = y;
    public ChunkPosType Z = z;
    public ChunkUVType  U = u;
    public ChunkUVType  V = v;

    public ChunkVertex(int x, int y, int z, UV uv) :
        this((ChunkPosType)x, (ChunkPosType)y, (ChunkPosType)z, uv.U, uv.V) {}
    
    public static implicit operator ChunkVertex((ChunkPosType x, ChunkPosType y, ChunkPosType z, ChunkUVType u, ChunkUVType v) t)
    {
        return new ChunkVertex(t.x, t.y, t.z, t.u, t.v);
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct UV(ChunkUVType u, ChunkUVType v)
    {
        public ChunkUVType U = u;
        public ChunkUVType V = v;
    }
}