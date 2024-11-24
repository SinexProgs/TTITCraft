using System.Runtime.CompilerServices;

namespace TTITCraft;

public static class MathUtils
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int FloorDivide(int a, int b) => a >= 0 ? a / b : (a - b + 1) / b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint SplitMix32(uint val)
    {
        unchecked
        {
            uint z = val + 0x9e3779b9;
            z ^= z >> 15; // 16 for murmur3
            z *= 0x85ebca6b;
            z ^= z >> 13;
            z *= 0xc2b2ae35;
            return z ^ (z >> 16);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint GPTRand(int x, int y, int z, int face)
    {
        unchecked
        {
            uint seed1 = (uint)x, seed2 = (uint)y, seed3 = (uint)z, modifier = (uint)face;
            // Combine inputs into a single value using bitwise operations and constants
            uint hash = 0x9E3779B9;        // A large prime
            hash ^= seed1 * 0x85EBCA6B;    // Multiply seed1 with another large prime
            hash ^= seed2 * 0xC2B2AE35;    // Multiply seed2 with a different prime
            hash ^= seed3 * 0x27D4EB2F;    // Multiply seed3 with yet another prime
            hash ^= modifier * 0x165667B1; // Include the modifier in the mix

            // Perform additional scrambling
            hash =  (hash ^ (hash >> 15)) * 0x1B873593;
            hash =  (hash ^ (hash >> 13)) * 0x85EBCA6B;
            hash ^= hash >> 16;

            // Return the absolute value to ensure non-negative results
            return hash;
        }
    }
}