// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static void M(int k, Action a, [CallerArgumentExpression("a")] string s = "", params int[] rest) { Console.WriteLine(s); a(); }

    static void Main()
    {
M(1, () => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } });
    }
}
