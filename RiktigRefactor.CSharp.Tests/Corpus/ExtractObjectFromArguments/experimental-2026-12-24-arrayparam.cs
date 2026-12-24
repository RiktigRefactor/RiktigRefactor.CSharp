// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@a*/Sum(int[] x, int y) { Console.WriteLine(x[0]); return x.Length + y; }
    static void Main()
    {
        var a0 = new[] { 1 };
        Console.WriteLine(Sum(a0, 2) + a0[0]);
    }
}
