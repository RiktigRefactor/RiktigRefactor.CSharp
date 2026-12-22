// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class C {
    void Foo(int x) { Console.WriteLine("inst " + x); }
    static void Foo(string x) { Console.WriteLine("static " + x); }
    public void M() { dynamic d = 5; /*[sel*/Foo(d);/*]sel*/ }
}
class P { static void Main() { try { new C().M(); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); } } }
