// ATTACK a M
using System;
interface I { void M(nint x) => Console.WriteLine("I"); }
class A : I { public virtual void /*@a*/N(IntPtr x) => Console.WriteLine("A"); }
class P { static void Main() { ((I)new A()).M(1); } }
