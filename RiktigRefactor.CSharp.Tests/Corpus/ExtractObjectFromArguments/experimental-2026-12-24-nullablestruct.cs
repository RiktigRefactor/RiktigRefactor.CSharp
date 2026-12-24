// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { int v; public override string ToString() => (++v).ToString(); }
class P
{
    static string /*@a*/Sum(S? x, int y) => x.ToString() + x.ToString();
    static void Main()
    {
        Console.WriteLine(Sum(new S(), 2));
    }
}
