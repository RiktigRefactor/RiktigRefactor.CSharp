// ATTACK a Finalize
// ATTACK b Finalize
using System; using System.Runtime.CompilerServices;
class A { ~A() { Console.WriteLine("~A"); } }
class B : A { protected virtual void /*@a*/Cleanup() { Console.WriteLine("B.Cleanup"); } }
class C : B { ~C() { Console.WriteLine("~C"); } }
class X { protected void /*@b*/Tidy() { Console.WriteLine("X.Tidy"); } }
class Y : X { ~Y() { Console.WriteLine("~Y"); } }
class P { [MethodImpl(MethodImplOptions.NoInlining)] static void Make() { new C(); new Y(); } static void Main() { Make(); GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); GC.WaitForPendingFinalizers(); Console.WriteLine("end"); } }
