// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class C(int n) {
    int Bump() { return ++n; }
    public void M() { int r = /*[sel*/Bump() + n/*]sel*/; Console.WriteLine(r); }
}
class P { static void Main() { new C(3).M(); } }
