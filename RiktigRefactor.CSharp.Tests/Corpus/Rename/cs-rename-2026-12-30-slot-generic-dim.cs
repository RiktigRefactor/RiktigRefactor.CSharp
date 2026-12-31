// ATTACK a M
using System;
interface I<T> { void M(T x) => Console.WriteLine("I"); }
class A<T> : I<T> { public virtual void /*@a*/N(int x) => Console.WriteLine("A"); }
class P { static void Main() { ((I<int>)new A<int>()).M(1); } }
