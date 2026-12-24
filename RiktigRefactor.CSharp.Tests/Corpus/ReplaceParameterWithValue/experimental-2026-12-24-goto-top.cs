// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int F(int /*@a*/x) { int n = 0; top: x++; n++; if (n < 3) goto top; return x; }
    static void Main()
    {
        Console.WriteLine(F(5));
    }
}
