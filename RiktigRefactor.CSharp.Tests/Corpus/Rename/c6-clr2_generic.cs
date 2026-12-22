// ATTACK a M
interface I<T> { void M(ref T x) { System.Console.WriteLine("I.M"); } }
class D<T> : I<T> { public virtual void /*@a*/N(out T x) { x = default!; System.Console.WriteLine("D.N"); } }
class P { static void Main() { int v = 0; ((I<int>)new D<int>()).M(ref v); new D<int>().N(out v); } }
