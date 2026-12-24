// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string /*@a*/Sum(dynamic x, int y) => K(x) + y;
    static string K(int x) => "i"; static string K(object x) => "o";
    static void Main()
    {
        Console.WriteLine(Sum(1, 2));
    }
}
