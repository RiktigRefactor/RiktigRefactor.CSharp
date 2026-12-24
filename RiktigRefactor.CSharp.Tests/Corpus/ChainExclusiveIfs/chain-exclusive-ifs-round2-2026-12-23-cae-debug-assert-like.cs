// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static object? G(Action a) { a(); return null; }

    static void Main()
    {

        try { ArgumentNullException.ThrowIfNull(G(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } })); } catch (Exception e) { Console.WriteLine(e.Message); }

    }
}
