// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(decimal /*@a*/x) { return x.ToString(); }
    static void Main()
    {
        Console.WriteLine(F(1.0m));
        Console.WriteLine(F(1.00m));
    }
}
