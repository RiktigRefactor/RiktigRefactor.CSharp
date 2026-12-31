// ATTACK a F
using System;
class C { public void F(object o) => Console.WriteLine("o"); } class D : C { public static void /*@a*/G(int o) => Console.WriteLine("i"); }
class P { static void Main() { dynamic d = new D(); try { d.F(1); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
