// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cc { public int[] a = new int[2]; public En GetEnumerator() => new En { c = this }; }
class En { public Cc c = null!; int k = -1; public ref readonly int Current => ref c.a[k]; public bool MoveNext() => ++k < 2; }
class P
{
    static unsafe void T(int i)
    {
        var c = new Cc(); c.a[0] = i; c.a[1] = i; foreach (int v in c) {
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); c.a[0] = 2; c.a[1] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
         Console.WriteLine(v);}
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
