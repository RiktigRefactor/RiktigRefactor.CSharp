// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class String { public static bool operator ==(String a, string b) { Console.WriteLine("eq"); return true; } public static bool operator !=(String a, string b) => false; public override bool Equals(object? o) => true; public override int GetHashCode() => 0; }
class P
{
    static unsafe void T(int i)
    {
        String v = new String();
        
        /*@a*/if (v == "1") { Console.WriteLine("first");  }
        if (v == "2") { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
