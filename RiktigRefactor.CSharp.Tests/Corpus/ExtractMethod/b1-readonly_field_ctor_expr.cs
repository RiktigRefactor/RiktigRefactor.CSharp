// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
struct S { public int v; public int Inc() { return ++v; } }
class C {
    readonly S _s;
    public C() { int r = /*[sel*/_s.Inc() + _s.Inc()/*]sel*/; Console.WriteLine(r + " " + _s.v); }
}
class P { static void Main() { new C(); } }
