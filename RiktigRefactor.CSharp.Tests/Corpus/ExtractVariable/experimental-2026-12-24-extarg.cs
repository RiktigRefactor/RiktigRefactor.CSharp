// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
static class X { public static int Plus(this int a, int b) => a + b; }
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }

    static void Main()
    {
        Console.WriteLine(Side(1).Plus(/*[a*/Side(2)/*]a*/));
    }
}
