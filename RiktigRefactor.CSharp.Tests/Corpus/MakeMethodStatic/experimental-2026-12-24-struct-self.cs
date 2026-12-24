// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct T { public int X; public int /*@a*/Swap() { var old = this; this = default; return old.X; } }
class P
{
    static void Main()
    {
        var s = new T { X = 3 };
        Console.WriteLine(s.Swap() + s.X);
    }
}
