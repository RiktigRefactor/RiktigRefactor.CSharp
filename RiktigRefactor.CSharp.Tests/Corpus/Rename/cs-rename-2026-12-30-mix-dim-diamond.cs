// ATTACK a M
using System;
interface I { void M() => Console.WriteLine("I"); } interface J : I { void I.M() => Console.WriteLine("J"); } interface K : I { void /*@a*/N() => Console.WriteLine("K"); } class A : J, K { } class P { static void Main() { ((I)new A()).M(); ((K)new A()).N(); } }
