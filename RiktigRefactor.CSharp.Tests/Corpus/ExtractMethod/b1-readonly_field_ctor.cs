// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
struct S { public int v; public void Inc() { v++; } }
class C {
    readonly S _s;
    public C() { /*[sel*/_s.Inc(); _s.Inc();/*]sel*/ Console.WriteLine(_s.v); }
}
class P { static void Main() { new C(); } }
