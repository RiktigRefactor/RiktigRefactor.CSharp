// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(object /*@a*/x) { return x.GetType().Name; }
    static void Main()
    {
        Console.WriteLine(F(5));
    }
}
