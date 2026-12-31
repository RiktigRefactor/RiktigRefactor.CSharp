// ATTACK a M
using System;
interface I<T> { void M(T x) => Console.WriteLine("I"); }
class B<T> { public virtual void /*@a*/N(T x) => Console.WriteLine("A"); }
class A<U> : B<U[]>, I<int[]> { }
class P { static void Main() { ((I<int[]>)new A<int>()).M(new int[0]); } }
