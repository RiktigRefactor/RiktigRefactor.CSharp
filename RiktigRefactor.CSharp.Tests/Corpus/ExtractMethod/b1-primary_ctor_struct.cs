// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
struct C(int n) {
    int Bump() { return ++n; }
    public void M() { int r = /*[sel*/Bump() * 10 + n/*]sel*/; Console.WriteLine(r); Console.WriteLine(n); }
}
class P { static void Main() { new C(3).M(); } }
