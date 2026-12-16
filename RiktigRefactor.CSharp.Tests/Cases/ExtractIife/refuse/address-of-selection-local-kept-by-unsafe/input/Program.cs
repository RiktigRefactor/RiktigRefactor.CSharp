using System;
using System.Runtime.CompilerServices;

class Program
{
    static unsafe void Main()
    {
        nint address;
        /*[*/int value = 12345;
        address = (nint)Unsafe.AsPointer(ref value);/*]*/
        UseStack();
        int seen = *(int*)address;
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
