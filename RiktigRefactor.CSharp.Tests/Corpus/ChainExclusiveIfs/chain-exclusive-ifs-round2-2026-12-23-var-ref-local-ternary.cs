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
var arr = new[] { 0, 1, 2, 3 }; Action a = () => arr[1] = 2; var w = 0; ref var v = ref (arr.Length > 1 ? ref arr[1] : ref w);
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
    }
}
