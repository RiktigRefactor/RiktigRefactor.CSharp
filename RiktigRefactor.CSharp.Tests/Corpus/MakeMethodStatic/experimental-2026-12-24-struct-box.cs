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
        object o = new S { X = 3 };
        Console.WriteLine(((S)o).Get(1) + ((S)o).X);
    }
}
