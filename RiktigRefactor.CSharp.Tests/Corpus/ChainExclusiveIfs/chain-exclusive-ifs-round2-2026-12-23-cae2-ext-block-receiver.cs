// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

static class X { extension(Action x) { public void M([CallerArgumentExpression("x")] string s = "") { Console.WriteLine(s); x(); } } }

class P
{

    static void Main()
    {
((Action)(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } })).M();
    }
}
