// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int X; public int /*@a*/Get(int a) { X += a; return X; } }
class P
{
    static readonly S Q = new S { X = 4 };
    static void Main()
    {
        Console.WriteLine(Q.Get(1) + Q.Get(1));
    }
}
