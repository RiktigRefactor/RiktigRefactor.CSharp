// ATTACK a M
using System;
interface I { static virtual void M() => Console.WriteLine("I"); }
class A : I { public virtual void /*@a*/N() => Console.WriteLine("A"); }
class P { static void Main() { F<A>(); } static void F<T>() where T : I { T.M(); } }
