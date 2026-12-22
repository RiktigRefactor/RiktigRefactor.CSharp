// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class C {
    readonly int _x;
    static void Set(ref int v) { v = 7; }
    public C() { /*[sel*/Set(ref _x);/*]sel*/ Console.WriteLine(_x); }
}
class P { static void Main() { new C(); } }
