// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    static int Bad() => throw new InvalidOperationException();
    static int F(int x, int y) => y;
    static void Main()
    {
        try { Console.WriteLine(/*@a*/F(Bad(), Side(2))); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
