// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@kept*/A() { const int k = 1; return k; }
    static int /*@a*/B() { const int k = 2; return k; }
    static void Main()
    {
        Console.WriteLine(B() + A());
    }
}
