// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    static int /*@a*/Sum(int x, int y, int z) => x * y - z;
    static void Main()
    {
        Console.WriteLine(Sum(y: Side(1), x: Side(2), z: Side(3)));
    }
}
