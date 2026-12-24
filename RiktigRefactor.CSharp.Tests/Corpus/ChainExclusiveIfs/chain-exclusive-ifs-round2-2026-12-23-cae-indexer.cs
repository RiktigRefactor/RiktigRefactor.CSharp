// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class C { public int this[Action a, [CallerArgumentExpression("a")] string s = ""] { get { Console.WriteLine(s); a(); return 0; } } }

class P
{

    static void Main()
    {

        var c = new C();
        _ = c[() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } }];

    }
}
