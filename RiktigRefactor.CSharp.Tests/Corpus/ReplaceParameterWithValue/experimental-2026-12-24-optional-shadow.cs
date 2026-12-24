// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(int /*@a*/x, int y) { return "two" + x + y; }
    static string F(long y) => "one" + y;
    static void Main()
    {
        Console.WriteLine(F(5, 6));
        Console.WriteLine(F(6));
    }
}
