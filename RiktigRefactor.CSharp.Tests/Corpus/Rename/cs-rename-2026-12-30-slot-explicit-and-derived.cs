// ATTACK a M
using System;
interface I { void M(); }
class A : I { void I.M() => Console.WriteLine("e"); }
class B : A { public virtual void /*@a*/N() => Console.WriteLine("v"); }
class C : B, I { }
class P { static void Main() { ((I)new C()).M(); ((I)new B()).M(); } }
