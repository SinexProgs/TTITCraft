using System.Runtime.CompilerServices;
using OpenTK.Mathematics;

namespace TTITCraft.Utils;

public static class VectorUtils
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3 Floor(Vector3 vector)
    {
        return new Vector3(MathF.Floor(vector.X), MathF.Floor(vector.Y), MathF.Floor(vector.Z));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3 ClampIndividual(Vector3 vector, float length)
    {
        return new Vector3(MathUtils.AbsMinBWithASign(vector.X, length),
                           MathUtils.AbsMinBWithASign(vector.Y, length),
                           MathUtils.AbsMinBWithASign(vector.Z, length));
    }
}