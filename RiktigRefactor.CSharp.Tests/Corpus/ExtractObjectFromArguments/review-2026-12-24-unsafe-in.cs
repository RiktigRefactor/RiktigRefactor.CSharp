// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
static class X { public static unsafe int* Address(this in int x) => (int*)Unsafe.AsPointer(ref Unsafe.AsRef(in x)); }
class P
{
    static unsafe int /*@a*/Sum(int x, int y)
    {
        var p = x.Address();
        *p = 9;
        return x + y;
    }
    static void Main() { Console.WriteLine(Sum(1, 2)); }
}
