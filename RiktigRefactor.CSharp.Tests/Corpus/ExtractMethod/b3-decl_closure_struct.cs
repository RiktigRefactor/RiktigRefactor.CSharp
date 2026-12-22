// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public void Inc() { v++; } }
class P { static void Main() {
    /*[sel*/S c = default; Func<int> f = () => c.v;/*]sel*/
    c.Inc(); Console.WriteLine(f()); } }
