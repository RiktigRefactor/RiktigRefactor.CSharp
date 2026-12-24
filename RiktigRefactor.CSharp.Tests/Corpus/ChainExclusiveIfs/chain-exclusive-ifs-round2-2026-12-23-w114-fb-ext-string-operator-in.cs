// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
ref struct RS { ref readonly string r; public RS(in string x) { r = ref x; } public void Set() { Unsafe.AsRef(in r) = "2"; } }
static class X { extension(string) { public static RS operator *(in string x, int y) => new RS(in x); } }
class P
{
    static unsafe void T(int i)
    {
        string v = i.ToString();
        
        /*@a*/if (v == "1") { Console.WriteLine("first"); var s = v * 2; s.Set(); }
        if (v == "2") { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
