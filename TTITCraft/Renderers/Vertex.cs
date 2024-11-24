using System.Runtime.InteropServices;

namespace TTITCraft.Renderers;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct Vertex(VertexPosType x, VertexPosType y, VertexPosType z, VertexUVType u, VertexUVType v)
{
    public const int PositionSize = sizeof(VertexPosType) * 3;
    public const int UVSize       = sizeof(VertexUVType)  * 2;
    public const int Size         = PositionSize + UVSize;
    
    public VertexPosType X = x;
    public VertexPosType Y = y;
    public VertexPosType Z = z;
    public VertexUVType  U = u;
    public VertexUVType  V = v;
    
    public static implicit operator Vertex((VertexPosType x, VertexPosType y, VertexPosType z, VertexUVType u, VertexUVType v) t)
    {
        return new Vertex(t.x, t.y, t.z, t.u, t.v);
    }
}