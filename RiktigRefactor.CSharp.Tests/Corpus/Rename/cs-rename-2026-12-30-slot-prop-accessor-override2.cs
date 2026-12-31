// ATTACK a X
using System;
class A { public virtual int get_X() => 1; }
class B : A { public virtual int /*@a*/N => 2; }
class C : B { public override int get_X() => 3; }
class P { static void Main() { A a = new C(); Console.WriteLine(a.get_X()); Console.WriteLine(((B)a).N); } }
