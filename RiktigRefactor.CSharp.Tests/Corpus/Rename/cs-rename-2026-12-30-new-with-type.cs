// ATTACK a union
// ATTACK b closed
// ATTACK c extension
// ATTACK d record
using System;
class /*@a*/A { public static int V = 1; public A M() => this; } class /*@b*/B { public B M() => this; } class /*@c*/C { public C M(int i) => this; public C() { } } class /*@d*/D { public D M() => this; public D F(D d) { D e(D x) => x; return e(d); } }
class P { static A F(A a) { A b = a; return b; } static B G(B b) => b; static void Main() { Console.WriteLine(F(new A()).M() != null); Console.WriteLine(G(new B()).M() != null); Console.WriteLine(new C().M(1) != null); Console.WriteLine(new D().M().F(new D()) != null); } }
