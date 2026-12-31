// ATTACK a M
using System;
unsafe interface I { void M(delegate* unmanaged[Cdecl, SuppressGCTransition]<void> x) => Console.WriteLine("I"); }
unsafe class A : I { public virtual void /*@a*/N(delegate* unmanaged[SuppressGCTransition, Cdecl]<void> x) => Console.WriteLine("A"); }
unsafe class P { static void Main() { ((I)new A()).M(null); } }
