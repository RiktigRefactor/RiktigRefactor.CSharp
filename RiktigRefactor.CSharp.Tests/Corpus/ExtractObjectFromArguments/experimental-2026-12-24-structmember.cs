// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int V; public void Bump() => V++; }
class P
{
    static int /*@a*/Sum(S x, int y) { x.Bump(); return x.V + y; }
    static void Main()
    {
        Console.WriteLine(Sum(new S(), 2));
    }
}
