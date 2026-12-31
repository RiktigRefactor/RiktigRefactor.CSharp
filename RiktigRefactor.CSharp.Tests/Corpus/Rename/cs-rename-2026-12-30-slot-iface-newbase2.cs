// ATTACK a M
using System;
interface I { void M() => Console.WriteLine("I"); } interface J : I { void /*@a*/N() => Console.WriteLine("J"); }
class A : J { }
class P { static void Main() { ((I)new A()).M(); ((J)new A()).N(); } }
