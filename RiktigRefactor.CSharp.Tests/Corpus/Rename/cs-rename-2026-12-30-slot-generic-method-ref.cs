// ATTACK a M
using System;
interface I { void M<T>(out T? x) { x = default; Console.WriteLine("I"); } }
class A : I { public virtual void /*@a*/N<U>(ref U? x) => Console.WriteLine("A"); }
class P { static void Main() { ((I)new A()).M<string>(out _); } }
