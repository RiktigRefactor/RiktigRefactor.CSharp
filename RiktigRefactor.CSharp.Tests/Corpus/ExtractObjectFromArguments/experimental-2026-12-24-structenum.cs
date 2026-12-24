// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@a*/Sum(List<int>.Enumerator x, int y) { var n = 0; while (x.MoveNext()) { if (++n > 5) break; } return n + y; }
    static void Main()
    {
        Console.WriteLine(Sum(new List<int> { 1, 2 }.GetEnumerator(), 2));
    }
}
