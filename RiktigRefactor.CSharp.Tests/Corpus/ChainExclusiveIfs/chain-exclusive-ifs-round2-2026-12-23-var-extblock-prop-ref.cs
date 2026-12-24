// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

static class H { public static int x; public static Action a = () => x = 2; }
static class X { extension(ref int v) { public int Q { get { var a = H.a;
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
return 0; } } } }
class P
{

    static void Main()
    {
for (var i = 0; i < 4; i++) { H.x = i; Console.WriteLine(H.x.Q); }
    }
}
