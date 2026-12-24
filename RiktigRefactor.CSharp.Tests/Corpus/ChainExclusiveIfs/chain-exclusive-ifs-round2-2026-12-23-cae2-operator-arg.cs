// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class C { public static int operator +(C c, int a) => a; }

class P
{
    static int F(Action a) { a(); return 1; }
    static void Main()
    {
var r = new C() + F(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } }); Console.WriteLine(r);
    }
}
