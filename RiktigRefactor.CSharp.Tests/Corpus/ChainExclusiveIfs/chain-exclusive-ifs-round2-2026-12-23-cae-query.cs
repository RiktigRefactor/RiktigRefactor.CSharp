// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static int M(Func<int> a, [CallerArgumentExpression("a")] string s = "") { Console.WriteLine(s); return a(); }

    static void Main()
    {

        var q = from x in new[] { 1, 2, 3 } select M(() => { var v = x; /*@a*/if (v == 1) { return 1; } if (v == 2) { return 2; } return 0; });
        foreach (var y in q) Console.WriteLine(y);

    }
}
