// ATTACK a -
// ATTACK b -
using System;
partial class P
{
    static partial void Part(int v);
    static void Main()
    {
        for (var i = 0; i < 4; i++) { Part(i); M(i); }
    }
    static void M(int v)
    {
        /*@a*/if (v == 1)
        {
            Console.WriteLine("M first");
        }
        if (v == 2)
        {
            Console.WriteLine("M second");
        }
    }
}
//// FILE Other.cs
using System;
partial class P
{
    static partial void Part(int v)
    {
        /*@b*/if (v == 1)
        {
            Console.WriteLine("Part first");
        }
        if (v == 2)
        {
            Console.WriteLine("Part second");
        }
    }
}
