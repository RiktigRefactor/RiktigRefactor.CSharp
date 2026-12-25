using System;

class Program
{
    static int last;

    static int Next() => ++last;

    static int Use(int only) => only;

    static int Use(int first, int second) => (first * 10) + second;

    static void Main()
    {
        var /*|*/next = Next();
        var used = Use(
#if LINUX
            Next(),
#endif
            next);
        if (used != 1)
        {
            throw new Exception($"Got {used}.");
        }
    }
}
