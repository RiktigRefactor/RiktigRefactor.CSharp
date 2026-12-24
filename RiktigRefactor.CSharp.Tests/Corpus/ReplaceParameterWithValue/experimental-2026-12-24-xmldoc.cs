// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    /// <summary><paramref name="x"/></summary>
    static int F(int /*@a*/x) { return x; }
    static void Main()
    {
        Console.WriteLine(F(5));
    }
}
