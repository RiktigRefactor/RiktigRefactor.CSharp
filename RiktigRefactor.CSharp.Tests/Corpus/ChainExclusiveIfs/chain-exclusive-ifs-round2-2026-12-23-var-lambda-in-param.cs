// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
delegate void D(in int v, Action a);
class P
{

    static void Main()
    {
D d = (in int v, Action a) => {
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
};
for (var i = 0; i < 4; i++) { var x = i; d(in x, () => x = 2); }
    }
}
