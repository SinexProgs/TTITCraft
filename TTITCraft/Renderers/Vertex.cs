using System.Runtime.InteropServices;

namespace TTITCraft.Renderers;

using PosType = float;
using UVType = float;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct Vertex(PosType x, PosType y, PosType z, UVType u, UVType v)
{
    public const int PositionSize = sizeof(PosType) * 3;
    public const int UVSize = sizeof(UVType) * 2;
    public const int Size = PositionSize + UVSize;
    
    public PosType X = x;
    public PosType Y = y;
    public PosType Z = z;
    public UVType U = u;
    public UVType V = v;
    
    public static implicit operator Vertex((PosType x, PosType y, PosType z, UVType u, UVType v) t)
    {
        return new Vertex(t.x, t.y, t.z, t.u, t.v);
    }
}