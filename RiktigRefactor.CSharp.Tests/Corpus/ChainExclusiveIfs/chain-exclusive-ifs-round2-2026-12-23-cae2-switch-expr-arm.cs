// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static int F(Action a) { a(); return 1; }
    static void M(int a, [CallerArgumentExpression("a")] string s = "") { Console.WriteLine(s); }

    static void Main()
    {
M(1 switch { 1 => F(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } }), _ => 0 });
    }
}
