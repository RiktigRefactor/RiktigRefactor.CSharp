// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }

    static void Main()
    {
        var arr = new int[1];
        try { arr[5] = /*[a*/Side(1)/*]a*/; } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
