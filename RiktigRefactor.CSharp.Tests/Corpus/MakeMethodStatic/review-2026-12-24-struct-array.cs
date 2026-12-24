// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int X; public int /*@a*/Get(int a) => X + a; }
class P
{
    static int Side() { Console.WriteLine("side"); return 1; }
    static void Main()
    {
        var arr = new S[1];
        try { Console.WriteLine(arr[3].Get(Side())); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
