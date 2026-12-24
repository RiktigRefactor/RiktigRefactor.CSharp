// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
static class X { extension(string x) { public static string operator *(string a, int y) => "2"; } }
class P
{
    static unsafe void T(int i)
    {
        string v = i.ToString();
        
        /*@a*/if (v == "1") { Console.WriteLine("first"); var w = v; w *= 2; }
        if (v == "2") { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
