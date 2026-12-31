// ATTACK a F
// ATTACK b F
using System;
class A { public void F(long i) => Console.WriteLine("A"); } class B : A { public void /*@a*/G(object i) => Console.WriteLine("B"); private void /*@b*/H(int i) => Console.WriteLine("Bp"); public void T() => F(1); }
class P { static void Main() { new B().F(1); new B().T(); } }
