// ATTACK a -
// ATTACK b -
using System;
static class E { public static int n; public static int A { get { Console.WriteLine("get"); return n++; } } public static int B => A; public const int K = 3; public static readonly int R = 4; }
class P
{
    static void T(int v)
    {
        /*@a*/if (v == E.A) { Console.WriteLine("first"); }
        if (v == E.B) { Console.WriteLine("second"); }
        /*@b*/if (v == E.K) { Console.WriteLine("k"); }
        if (v == E.R) { Console.WriteLine("r"); }
    }
    static void Main() { T(0); T(1); T(3); }
}
