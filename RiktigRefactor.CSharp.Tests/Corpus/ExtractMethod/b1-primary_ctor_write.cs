// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class C(int n) {
    void Show() { Console.WriteLine(n); }
    public void M() { /*[sel*/n++; Show();/*]sel*/ Console.WriteLine(n); }
}
class P { static void Main() { new C(3).M(); } }
