// ATTACK a M
using System;
interface I { void M() => Console.WriteLine("I"); } interface J { void /*@a*/N() => Console.WriteLine("J"); }
class A : I, J { public void N() => Console.WriteLine("AN"); }
class P { static void Main() { ((I)new A()).M(); ((J)new A()).N(); } }
