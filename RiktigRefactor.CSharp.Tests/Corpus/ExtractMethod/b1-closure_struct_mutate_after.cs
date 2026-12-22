// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
struct S { public int v; public void Inc() { v++; } }
class P {
    static void Main() { S s = default; Func<int> f;
        /*[sel*/f = () => s.v;/*]sel*/
        s.Inc(); Console.WriteLine(f()); }
}
