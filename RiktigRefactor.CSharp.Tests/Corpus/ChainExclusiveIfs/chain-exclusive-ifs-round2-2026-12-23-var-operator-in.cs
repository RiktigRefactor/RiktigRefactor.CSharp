// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

struct S { public static Action A = () => { }; public static S operator +(S s, in int v) { var a = A;
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
return s; } }
class P
{

    static void Main()
    {
for (var i = 0; i < 4; i++) { var x = i; S.A = () => x = 2; _ = new S() + x; }
    }
}
