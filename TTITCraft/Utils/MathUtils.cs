using System.Runtime.CompilerServices;

namespace TTITCraft.Utils;

public static class MathUtils
{
    public const float Deg2Rad = (float)(Math.PI / 180.0);
    public const float Rad2Deg = (float)(180.0 / Math.PI);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int FloorDivide(int a, int b) => a >= 0 ? a / b : (a - b + 1) / b;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int PseudoRandom(int seed)
    {
        unchecked
        {
            const int a = 1664525;
            const int c = 1013904223;
            int       x = seed;

            x ^= x >> 13;
            x *= a;
            x ^= x >> 17;
            x += c;
            x ^= x >> 5;

            return x;
        }
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float AbsMax(float a, float b) => MathF.Abs(a) > MathF.Abs(b) ? a : b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float AbsMin(float a, float b) => MathF.Abs(a) < MathF.Abs(b) ? a : b;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float AbsMinBWithASign(float a, float b) => MathF.Abs(a) < MathF.Abs(b) ? a : b * MathF.Sign(a);
}