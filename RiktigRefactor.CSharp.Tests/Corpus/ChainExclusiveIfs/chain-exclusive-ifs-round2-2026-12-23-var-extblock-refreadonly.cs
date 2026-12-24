// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

static class X { extension(ref readonly int v) { public void M(Action a) {
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
} } }
class P
{

    static void Main()
    {
for (var i = 0; i < 4; i++) { var x = i; x.M(() => x = 2); }
    }
}
