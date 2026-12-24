// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class C { public C(Action a, [CallerArgumentExpression("a")] string s = "") { Console.WriteLine(s); a(); } public C() : this(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } }) { } }

class P
{

    static void Main()
    {
new C();
    }
}
