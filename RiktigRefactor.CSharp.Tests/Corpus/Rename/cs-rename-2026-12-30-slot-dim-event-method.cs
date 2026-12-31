// ATTACK a add_M
// ATTACK b remove_M
using System;
interface I { event Action M { add { Console.WriteLine("Ia"); } remove { Console.WriteLine("Ir"); } } }
class A : I { public virtual void /*@a*/N(Action q) => Console.WriteLine("Aa"); public virtual void /*@b*/O(Action q) => Console.WriteLine("Ar"); }
class P { static void Main() { ((I)new A()).M += null; ((I)new A()).M -= null; } }
