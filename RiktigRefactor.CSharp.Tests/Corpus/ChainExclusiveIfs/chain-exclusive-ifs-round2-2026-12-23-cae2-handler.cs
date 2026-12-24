// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

[InterpolatedStringHandler]
struct H { public H(int a, int b) { } public void AppendFormatted(Action x, [CallerArgumentExpression("x")] string s = "") { Console.WriteLine(s); x(); } public void AppendLiteral(string s) { } }

class P
{
    static void M(H h) { }
    static void Main()
    {
M($"{(Action)(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } })}");
    }
}
