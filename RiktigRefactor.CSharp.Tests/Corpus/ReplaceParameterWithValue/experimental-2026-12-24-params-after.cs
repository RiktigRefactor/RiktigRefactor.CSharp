// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int F(int /*@a*/x, params int[] r) { return x + r.Length; }
    static void Main()
    {
        Console.WriteLine(F(5, 1, 2));
    }
}
