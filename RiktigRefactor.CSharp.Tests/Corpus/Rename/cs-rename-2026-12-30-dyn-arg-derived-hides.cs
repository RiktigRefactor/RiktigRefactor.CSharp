// ATTACK a F
using System;
class C { public void F(object o) => Console.WriteLine("o"); } class D : C { public void /*@a*/G(int o) => Console.WriteLine("i"); }
class P { static void Main() { dynamic d = 1; C c = new D(); c.F(d); new D().F(d); } }
