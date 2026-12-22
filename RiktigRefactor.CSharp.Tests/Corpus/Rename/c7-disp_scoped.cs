// ATTACK a M
using System;
interface I { void M(scoped Span<int> x) { Console.WriteLine("I.M"); } }
class D : I { public void /*@a*/N(Span<int> x) { Console.WriteLine("D.N"); } }
class P { static void Main() { ((I)new D()).M(default); new D().N(default); } }
