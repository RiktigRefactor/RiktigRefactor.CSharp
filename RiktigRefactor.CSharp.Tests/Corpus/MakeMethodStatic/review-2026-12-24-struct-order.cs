// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int X; public readonly int /*@a*/Get(int a) => X + a; }
class P
{
    static S s;
    static int Set() { s.X = 9; return 1; }
    static void Main()
    {
        Console.WriteLine(s.Get(Set()));
    }
}
