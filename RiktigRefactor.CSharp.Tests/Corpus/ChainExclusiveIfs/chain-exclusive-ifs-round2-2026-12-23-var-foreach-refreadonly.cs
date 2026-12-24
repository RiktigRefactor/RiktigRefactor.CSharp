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
Action a = () => { }; var arr = new[] { 0, 1, 2, 3 }; a = () => arr[1] = 2; foreach (ref readonly var v in arr.AsSpan()) {
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
}
    }
}
