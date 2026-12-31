// ATTACK a M
using System;
interface I { void M(); } interface J : I { new void /*@a*/N() => Console.WriteLine("J"); }
class A : J { public void M() => Console.WriteLine("A"); }
class P { static void Main() { ((I)new A()).M(); ((J)new A()).N(); } }
