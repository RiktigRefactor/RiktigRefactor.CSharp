// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
static class H { public static S s; } readonly struct S(int x) { public readonly int X = x; public int /*@a*/Get() { H.s = new S(5); return X; } }
class P
{
    static void Main()
    {
        Console.WriteLine(H.s.Get());
    }
}
