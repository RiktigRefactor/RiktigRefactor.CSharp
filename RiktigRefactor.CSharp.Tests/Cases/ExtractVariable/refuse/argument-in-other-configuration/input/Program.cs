using System;

class Program
{
    static int last;

    static int Next() => ++last;

    static int Use(int only) => only;

    static int Use(int first, int second) => (first * 10) + second;

    static void Main()
    {
        var used = Use(
#if NEVER_DEFINED
            Next(),
#endif
            /*[*/Next()/*]*/);
        if (used != 1 && used != 12)
        {
            throw new Exception($"The arguments were evaluated in another order: {used}.");
        }
    }
}
