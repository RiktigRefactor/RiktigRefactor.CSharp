// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void Main()
    {
        int F(int /*@a*/x, int y) { Func<int> g = () => x; return g() + y; }
        Console.WriteLine(F(3, 4));
    }
}
