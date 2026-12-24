// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    static IEnumerable<int> It() 
    {
        yield return Side(1) + /*[a*/Side(2)/*]a*/;
    }
    static void Main()
    {
        foreach (var i in It()) { Console.WriteLine(i); }
    }
}
