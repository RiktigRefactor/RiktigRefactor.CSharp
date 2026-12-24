// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int F(int a, int b) => a - b;
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    static void Main()
    {
        Console.WriteLine(F(b: Side(1), a: /*[a*/Side(2)/*]a*/));
    }
}
