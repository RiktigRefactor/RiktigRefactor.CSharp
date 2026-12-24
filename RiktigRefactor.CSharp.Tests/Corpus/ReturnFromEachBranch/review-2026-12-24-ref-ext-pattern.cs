// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
static class X { extension(ref int x) { public void Inc() => x++; public int Next => ++x; } public static void Deconstruct(this ref int x, out int a, out int b) { x++; a = x; b = 0; } public static IEnumerator<int> GetEnumerator(this ref int x) { x++; return new List<int> { x }.GetEnumerator(); } public static void OldInc(this ref int x) => x++; }
class P
{
    static int M(int c)
    {
        int v = 0;
        /*@a*/if (c == 1)
        {
            Console.WriteLine(v is { Next: 2 });
            v = v + 1;
        }
        else
        {
            v = 2;
        }

        return /*@a*/v;
    }
    static void Main()
    {
        Console.WriteLine(M(1));
    }
}
