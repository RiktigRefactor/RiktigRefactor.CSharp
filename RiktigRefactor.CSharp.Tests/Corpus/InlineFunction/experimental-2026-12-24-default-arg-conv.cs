// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(long x) => K(x);
    static string K(long x) => "l"; static string K(int x) => "i";
    static void Main()
    {
        Console.WriteLine(/*@a*/F(1));
    }
}
