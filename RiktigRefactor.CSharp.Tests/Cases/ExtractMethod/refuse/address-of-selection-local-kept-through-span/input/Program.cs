using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

unsafe class Registry
{
    static int* kept;

    public static void Keep(ReadOnlySpan<int> values) => kept = (int*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(values));

    public static int Read() => *kept;
}

class Program
{
    static void Main()
    {
        /*[*/int value = 12345;
        Registry.Keep(new ReadOnlySpan<int>(in value));/*]*/
        UseStack();
        int seen = Registry.Read();
        Console.WriteLine(seen);
        if (seen != 12345)
            throw new Exception("the local the pointer points to no longer exists: " + seen);
    }

    // Uses the stack where the frame of a method called from Main was, overwriting what was left there.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void UseStack()
    {
        Span<long> filler = stackalloc long[256];
        filler.Fill(-1);
    }
}
