// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class Lib { [System.Diagnostics.CodeAnalysis.Experimental("EXP001")] public static int E() => 4; }
class P {
#pragma warning disable EXP001
    static void M() { int a = 1; /*[sel*/a += Lib.E();/*]sel*/ Console.WriteLine(a); }
#pragma warning restore EXP001
    static void Main() { M(); }
}
