using System;

class Program
{
    static int Total = 1;

    static int Bump()
    {
        Total = 10;
        return 1;
    }

    static void Main()
    {
        Total += /*[*/Bump()/*]*/;
        if (Total != 2)
        {
            throw new Exception($"Expected 2 but got {Total}.");
        }
    }
}
