// ATTACK a M
using System;
interface I { void M(); }
class A : I { void I.M() => Console.WriteLine("e"); public virtual void /*@a*/N() => Console.WriteLine("v"); }
class B : A { }
class C : B, I { }
class P { static void Main() { ((I)new C()).M(); ((I)new A()).M(); } }
