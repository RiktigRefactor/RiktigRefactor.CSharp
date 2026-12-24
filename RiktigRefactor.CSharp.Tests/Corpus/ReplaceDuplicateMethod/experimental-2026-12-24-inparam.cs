// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int c = 1;
    static int /*@kept*/A(int x) { c++; return x; }
    static int /*@a*/B(in int x) { c++; return x; }
    static void Main()
    {
        Console.WriteLine(B(c) + A(5));
    }
}
