// ATTACK a y
// ATTACK b b
// ATTACK c value
using System;
class B { public virtual int M(int x, int y = 5) => x * 10 + y; public virtual int N(int a) => a; }
class D : B { public override int M(int /*@a*/p, int y2 = 6) => p * 100 + y2; public override int N(int /*@b*/a) => a + 1; public int Q { set { int /*@c*/v = 4; Console.WriteLine(v + value); } } }
class P { static void Main() { D d = new D(); B b = d; Console.WriteLine(b.M(x: 1, y: 2)); Console.WriteLine(d.M(p: 1, y2: 3)); Console.WriteLine(d.M(1)); Console.WriteLine(b.N(a: 3)); d.Q = 1; } }
