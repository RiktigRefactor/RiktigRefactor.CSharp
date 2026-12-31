// ATTACK a F
using System;
class C { public void F(object o) => Console.WriteLine("o"); } class D : C { private void /*@a*/G(int o) => Console.WriteLine("i"); }
class P { static void Main() { dynamic d = new D(); d.F(1); } }
