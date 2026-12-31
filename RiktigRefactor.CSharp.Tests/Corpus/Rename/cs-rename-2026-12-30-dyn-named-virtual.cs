// ATTACK a a
using System;
class A { public virtual void F(int a, int b) => Console.WriteLine("A"); }
class B : A { public override void F(int /*@a*/b, int c) => Console.WriteLine(b * 10 + c); }
class P { static void Main() { dynamic d = new B(); try { d.F(b: 1, a: 2); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
