// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
static int F(Func<int> f) => f();
    static void Main()
    {
var q = from x in new[] { 0, 1, 2 } let v = x select F(() => { Action a = () => { };
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
return 0; }); foreach (var y in q) { }
    }
}
