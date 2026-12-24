// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int X = 9;
    static int /*@a*/Sum(int x, int y) { int X() => 3; return x + y + X() + P.X; }
    static void Main()
    {
        Console.WriteLine(Sum(1, 2));
    }
}
