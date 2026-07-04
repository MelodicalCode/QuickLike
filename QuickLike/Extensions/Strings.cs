using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace QuickLike.Extensions;

public static class Strings
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public unsafe static bool IsEqualToCaseSensitive(this string input, string other)
    {
        if (ReferenceEquals(input, other))
            return true;

        if (input is null || other is null || input.Length != other.Length)
            return false;

        ref byte left = ref Unsafe.As<char, byte>(ref MemoryMarshal.GetReference(input.AsSpan()));
        ref byte right = ref Unsafe.As<char, byte>(ref MemoryMarshal.GetReference(other.AsSpan()));

        nuint offset = 0;
        nuint byteLength = (nuint)input.Length * 2;
        nuint stride = (nuint)sizeof(nuint);

        while (byteLength >= stride * 4)
        {
            if (Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref left, (nint)offset))
                != Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref right, (nint)offset)))
                return false;

            offset += stride;

            if (Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref left, (nint)offset))
                != Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref right, (nint)offset)))
                return false;

            offset += stride;

            if (Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref left, (nint)offset))
                != Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref right, (nint)offset)))
                return false;

            offset += stride;

            if (Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref left, (nint)offset))
                != Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref right, (nint)offset)))
                return false;

            offset += stride;
            byteLength -= stride * 4;
        }

        while (byteLength >= stride)
        {
            if (Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref left, (nint)offset))
                != Unsafe.ReadUnaligned<nuint>(ref Unsafe.AddByteOffset(ref right, (nint)offset)))
                return false;

            offset += stride;
            byteLength -= stride;
        }

        if ((byteLength & 2) != 0)
        {
            if (Unsafe.ReadUnaligned<ushort>(ref Unsafe.AddByteOffset(ref left, (nint)offset))
                != Unsafe.ReadUnaligned<ushort>(ref Unsafe.AddByteOffset(ref right, (nint)offset)))
                return false;
        }

        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsEqualToCaseInsensitive(this string input, string other)
    {
        if (ReferenceEquals(input, other))
            return true;

        if (input is null || other is null || input.Length != other.Length)
            return false;

        for (int i = 0; i < input.Length; i++)
        {
            uint left = input[i];
            uint right = other[i];

            if ((left | right) > 0x7F)
                return false;

            if (left == right)
                continue;

            if ((left | 0x20) != (right | 0x20))
                return false;
        }

        return true;
    }
}