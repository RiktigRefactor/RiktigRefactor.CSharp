// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(float /*@a*/x) { return x.ToString(); }
    static void Main()
    {
        Console.WriteLine(F(0f));
        Console.WriteLine(F(-0f));
    }
}
