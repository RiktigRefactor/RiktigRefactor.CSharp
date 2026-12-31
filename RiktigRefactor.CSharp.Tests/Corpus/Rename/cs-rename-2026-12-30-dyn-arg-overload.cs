// ATTACK a F
using System;
class C { public void F(object o) => Console.WriteLine("o"); public void /*@a*/G(int o) => Console.WriteLine("i"); }
class P { static void Main() { dynamic d = 1; new C().F(d); } }
