// ATTACK a get_X
using System;
class A { public virtual int X => 1; }
class B : A { public virtual int /*@a*/N() => 2; }
class C : B { public override int X => 3; }
class P { static void Main() { A a = new C(); Console.WriteLine(a.X); Console.WriteLine(((B)a).N()); } }
