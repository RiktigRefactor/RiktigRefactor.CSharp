// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cs { public static bool operator ==(Cs? a, Cs? b) { Console.WriteLine("eq"); return true; } public static bool operator !=(Cs? a, Cs? b) => false; public override bool Equals(object? o) => true; public override int GetHashCode() => 0; }
class P
{
    static unsafe void T(int i)
    {
        Cs? v = new Cs();
        
        /*@a*/if (v == null) { Console.WriteLine("first");  }
        if (v == null) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
