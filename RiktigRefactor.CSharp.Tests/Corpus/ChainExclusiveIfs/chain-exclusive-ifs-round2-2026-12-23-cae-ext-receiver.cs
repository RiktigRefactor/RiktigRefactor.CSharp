// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

static class X { public static void Ext(this Action a, [CallerArgumentExpression("a")] string s = "") { Console.WriteLine(s); a(); } }

class P
{

    static void Main()
    {

        ((Action)(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } })).Ext();

    }
}
