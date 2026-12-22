// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
struct S { public int v; public int Inc() { return ++v; } }
class C {
    static readonly S _s;
    static C() { int r = /*[sel*/_s.Inc() + _s.Inc()/*]sel*/; Console.WriteLine(r + " " + _s.v); }
    public static void Touch() { }
}
class P { static void Main() { C.Touch(); } }
