// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
struct S { public int v; public void M() { var t = this; Action a = () => { };
        /*@a*/if (this.v == 1) { Console.WriteLine("one"); v = 2; }
        if (this.v == 2) { Console.WriteLine("two"); } } }
class P
{

    static void Main()
    {
new S { v = 1 }.M();
    }
}
