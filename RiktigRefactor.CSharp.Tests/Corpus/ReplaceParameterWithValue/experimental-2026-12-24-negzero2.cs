// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(double /*@a*/x) { return x.ToString(); }
    static void Main()
    {
        Console.WriteLine(F(-0.0));
        Console.WriteLine(F(0.0));
    }
}
