// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct M { public int v; public static M operator +(M a, M b) => new M { v = a.v + b.v }; public static M operator checked +(M a, M b) => new M { v = -1 }; }
class P { static M Add(M a, M b) { checked { return Wrap(() => /*[sel*/a + b/*]sel*/); } } static M Wrap(Func<M> f) => f();
    static void Main() { Console.WriteLine(Add(new M { v = 1 }, new M { v = 2 }).v); } }
