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
Action a = () => { }; using var s = new System.IO.MemoryStream(); string? v = s.CanRead ? "1" : null;
        /*@a*/if (v == "1") { Console.WriteLine("one"); a(); }
        if (v == null) { Console.WriteLine("two"); }
    }
}
