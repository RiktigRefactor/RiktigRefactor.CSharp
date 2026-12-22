// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class C(int n) {
    public void M() { Action a = () => n++; /*[sel*/a(); Console.WriteLine(n);/*]sel*/ }
}
class P { static void Main() { new C(3).M(); } }
