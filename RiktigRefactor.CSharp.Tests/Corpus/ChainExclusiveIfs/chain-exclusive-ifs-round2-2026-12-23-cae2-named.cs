// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static void M(Action a, [CallerArgumentExpression("a")] string s = "", int s2 = 0) { Console.WriteLine(s); a(); }

    static void Main()
    {
M(s2: 1, a: () => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } });
    }
}
