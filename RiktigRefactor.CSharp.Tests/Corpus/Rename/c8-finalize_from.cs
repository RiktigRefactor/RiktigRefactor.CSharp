// ATTACK a Fin
using System; using System.Runtime.CompilerServices;
class B { protected void /*@a*/Finalize() { Console.WriteLine("B.Finalize"); } }
class C : B { ~C() { Console.WriteLine("~C"); } }
class P { [MethodImpl(MethodImplOptions.NoInlining)] static void Make() { new C(); } static void Main() { Make(); GC.Collect(); GC.WaitForPendingFinalizers(); Console.WriteLine("end"); } }
