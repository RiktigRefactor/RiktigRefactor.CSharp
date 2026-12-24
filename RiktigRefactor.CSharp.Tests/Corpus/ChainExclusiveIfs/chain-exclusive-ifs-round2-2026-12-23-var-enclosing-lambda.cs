// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static void Main()
    {
for (var i = 0; i < 4; i++) { var v = i; Action a = () => v = 2; Action b = () => {
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
}; b(); }
    }
}
