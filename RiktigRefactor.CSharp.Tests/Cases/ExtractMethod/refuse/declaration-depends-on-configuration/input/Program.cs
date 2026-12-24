using System;

class Program
{
#if NEVER_DEFINED
    static long Size() => 2;
#else
    static int Size() => 2;
#endif

    static void Main()
    {
        /*[*/var size = Size();/*]*/
        if (size != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
