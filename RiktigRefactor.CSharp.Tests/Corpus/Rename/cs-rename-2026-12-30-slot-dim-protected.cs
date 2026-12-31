// ATTACK a M
using System;
interface I { void M() => Console.WriteLine("I"); }
class A : I { protected virtual void /*@a*/N() => Console.WriteLine("A"); }
class P { static void Main() { ((I)new A()).M(); } }
