// ATTACK a M
using System;
interface I { void M(out int x) { x = 1; } }
class B { public virtual void /*@a*/N(ref int x) { x = 2; } }
class A : B, I { }
class P { static void Main() { ((I)new A()).M(out var y); Console.WriteLine(y); } }
