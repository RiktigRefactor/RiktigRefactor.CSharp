// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class Lib { [System.Diagnostics.CodeAnalysis.Experimental("EXP001")] public static int E() => 4; }
class P {
    static void M() { int a = 1;
#pragma warning disable EXP001
        /*[sel*/a += Lib.E();/*]sel*/
#pragma warning restore EXP001
        Console.WriteLine(a); }
    static void Main() { M(); }
}
