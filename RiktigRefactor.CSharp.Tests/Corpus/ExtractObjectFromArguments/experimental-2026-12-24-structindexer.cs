// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { int v; public int V => v; public int this[int i] => ++v; }
class P
{
    static int /*@a*/Sum(S x, int y) { var z = x[0]; return x.V + y + z; }
    static void Main()
    {
        Console.WriteLine(Sum(new S(), 2));
    }
}
