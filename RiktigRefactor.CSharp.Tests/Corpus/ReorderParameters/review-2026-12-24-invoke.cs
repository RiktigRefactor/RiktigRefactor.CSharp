// ATTACK a y,x
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    public int /*@a*/M(int x, int y) => x - y;
    static void Main()
    {
        Console.WriteLine(new P().M(1, 2));
        Console.WriteLine(typeof(P).GetMethod("M").Invoke(new P(), new object[] { 4, 5 }));
    }
}
