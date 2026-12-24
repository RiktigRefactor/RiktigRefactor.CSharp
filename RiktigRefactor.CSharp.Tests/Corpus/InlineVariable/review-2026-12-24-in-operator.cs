// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class W { public static int count = 1; int v; public static explicit operator W(in int x) { count++; return new W { v = x }; } public override string ToString() => v.ToString(); }
class P
{
    static void Main()
    {
        var /*@a*/value = W.count;
        Console.WriteLine((W)value);
    }
}
