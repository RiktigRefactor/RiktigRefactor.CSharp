// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static object /*@kept*/A(int x) => x;
    static object /*@a*/B(long x) => x;
    static void Main()
    {
        Console.WriteLine(B(5).GetType() + "" + A(1));
    }
}
