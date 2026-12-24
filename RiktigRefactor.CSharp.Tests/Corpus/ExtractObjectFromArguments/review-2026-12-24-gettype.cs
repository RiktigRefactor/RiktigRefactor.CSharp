// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@a*/Sum(int x, int y) => x + y;
    static void Main()
    {
        Console.WriteLine(Sum(1, 2));
        Console.WriteLine(typeof(P).Assembly.GetType("Point") == null);
    }
}
