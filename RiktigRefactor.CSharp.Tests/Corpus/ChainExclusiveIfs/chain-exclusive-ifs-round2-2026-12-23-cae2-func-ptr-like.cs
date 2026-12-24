// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static void M0(Action a) { M(a); }
    static void M(Action a, [CallerArgumentExpression("a")] string s = "") { Console.WriteLine(s); a(); }

    static void Main()
    {
Action<Action> m = M0; m(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } });
    }
}
