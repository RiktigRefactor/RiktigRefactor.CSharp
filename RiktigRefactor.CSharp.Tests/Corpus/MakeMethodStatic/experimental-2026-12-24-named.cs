// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    string /*@a*/Name(int x, int y) => x + "," + y;
    static void Main()
    {
        Console.WriteLine(new P().Name(y: Side(1), x: Side(2)));
    }
}
