// ATTACK a M
using System;
interface I { void M<T>(T x) => Console.WriteLine("I"); }
class A : I { public virtual void /*@a*/N<T>(T x) where T : class => Console.WriteLine("A"); }
class P { static void Main() { ((I)new A()).M("a"); } }
