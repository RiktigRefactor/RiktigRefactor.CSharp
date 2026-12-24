// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(string? v)
    {
        /*@a*/if (v == "a\nb") { Console.WriteLine("first"); }
        if (v == """
            a
            b
            """) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new string?[] { "a", "A", "", null, new string('a', 1), "\0", "a\0", "é", "e\u0301", "{0}", "a\r\nb", "a\nb" }) { T(x); }
    }
}
