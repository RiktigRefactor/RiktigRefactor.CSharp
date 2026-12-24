// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static (int a, int b) /*@kept*/A() => (1, 2);
    static (int b, int a) /*@a*/B() => (1, 2);
    static void Main()
    {
        Console.WriteLine(B().a + "" + B().b + A().a);
    }
}
