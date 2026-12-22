// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
struct S { public int v; public int Inc() { return ++v; } }
class C {
    readonly S _s;
    public int X { get { return _s.v; } init { /*[sel*/_s.Inc(); _s.Inc();/*]sel*/ } }
}
class P { static void Main() { var c = new C { X = 1 }; Console.WriteLine(c.X); } }
