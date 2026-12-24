// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static object /*@kept*/A(int x) => x;
    static dynamic /*@a*/B(int x) => x;
    static void Main()
    {
        Console.WriteLine((B(5) + 1).ToString() + A(1));
    }
}
