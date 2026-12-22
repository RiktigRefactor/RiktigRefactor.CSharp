// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class Lib { [Obsolete("no", true)] public static int E() => 4; }
class P {
    [Obsolete("no", true)]
    static void M() { int a = 1; /*[sel*/a += Lib.E();/*]sel*/ Console.WriteLine(a); }
    static void Main() { typeof(P).GetMethod("M", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.Invoke(null, null); }
}
