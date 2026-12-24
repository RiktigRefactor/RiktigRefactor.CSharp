// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    static int F(int /*@a*/x, int y) { return x * y; }
    static void Main()
    {
        Console.WriteLine(F(y: Side(1), x: 5));
        Console.WriteLine(F(5, Side(2)));
    }
}
