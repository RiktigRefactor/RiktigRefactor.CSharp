// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
static class US
{
    public static unsafe void Run(bool p, bool q, int m)
    {
        bool* pp = &p; int* pi = &m;
        /*@a*/if (*pp && pi != null && *pi > 1 && pp[0]) Console.WriteLine("s");
        Span<int> sp = stackalloc int[] { m, 2 };
        /*@b*/if (sp[0] > 0 && sp is [_, 2] && stackalloc int[2].Length == 2) Console.WriteLine("t");
        int? ni = p ? m : null; string? s = q ? "ab" : null;
        /*@c*/if (ni is { } v && v > 1 && s?.Length == 2 && s is [.., 'b']) Console.WriteLine("u" + v);
        /*@d*/if (s?.Length > 1 && (s ??= "z") is not null && ni.HasValue) Console.WriteLine("v");
        var tup = (p, q);
        /*@e*/if (tup is (true, var b2) && b2) Console.WriteLine("w");
        /*@f*/if (tup.p && tup.q && tup == (true, true)) Console.WriteLine("x");
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            US.Run(p, q, m);
        }
    }
}
