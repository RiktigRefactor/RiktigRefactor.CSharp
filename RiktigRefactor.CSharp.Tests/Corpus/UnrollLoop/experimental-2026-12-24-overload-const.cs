// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string K(byte x) => "b"; static string K(object x) => "o";
    static void Main()
    {
        /*@a*/foreach (var c in new[] { 1, 2 })
        {
            Console.WriteLine(K(c));
        }
    }
}
