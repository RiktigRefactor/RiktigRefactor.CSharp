// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string /*@a*/Sum(int x, int y) => $"{x:000}{y,4}{(x > 0 ? 1 : 2)}";
    static void Main()
    {
        Console.WriteLine(Sum(1, 2));
    }
}
