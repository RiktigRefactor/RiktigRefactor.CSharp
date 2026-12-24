// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int x = 9;
    static int F(int /*@a*/x) { return x + P.x; }
    static void Main()
    {
        Console.WriteLine(F(5));
    }
}
