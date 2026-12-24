// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int X; public int /*@a*/Get(int a) { X += a; return X; } }
class P
{
    static void Main()
    {
        foreach (var s in new[] { new S() }) { Console.WriteLine(s.Get(1) + s.Get(1)); }
    }
}
