// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
record C(int v) { public int W = ((Func<int>)(() => { Action a = () => { };
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
return 0; }))(); }
class P
{

    static void Main()
    {
for (var i = 0; i < 4; i++) { Console.WriteLine(new C(i).W); }
    }
}
