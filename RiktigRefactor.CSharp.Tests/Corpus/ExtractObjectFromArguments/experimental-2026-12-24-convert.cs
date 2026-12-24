// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string /*@a*/Sum(object x, string y) => x.GetType().Name + (y == null);
    static void Main()
    {
        Console.WriteLine(Sum(1, null));
    }
}
