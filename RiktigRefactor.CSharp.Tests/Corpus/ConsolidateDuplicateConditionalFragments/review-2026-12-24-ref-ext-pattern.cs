// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
static class X { extension(ref int x) { public void Inc() => x++; public int Next => ++x; } public static void Deconstruct(this ref int x, out int a, out int b) { x++; a = x; b = 0; } public static IEnumerator<int> GetEnumerator(this ref int x) { x++; return new List<int> { x }.GetEnumerator(); } public static void OldInc(this ref int x) => x++; }
class P
{
    static void Main()
    {
        int count = 1;
        /*@a*/if (count is { Next: 2 })
        {
            Console.WriteLine("a");
            Console.WriteLine(count is { Next: 2 });
        }
        else
        {
            Console.WriteLine("b");
            Console.WriteLine(count is { Next: 2 });
        }
        Console.WriteLine(count);
    }
}
