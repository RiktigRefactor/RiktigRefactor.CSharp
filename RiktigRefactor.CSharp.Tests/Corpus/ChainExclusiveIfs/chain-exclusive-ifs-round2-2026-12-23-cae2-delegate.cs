// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
delegate void D(Action a, [CallerArgumentExpression("a")] string s = "");
class P
{

    static void Main()
    {
D d = (a, s) => { Console.WriteLine(s); a(); };
 d(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } });
    }
}
