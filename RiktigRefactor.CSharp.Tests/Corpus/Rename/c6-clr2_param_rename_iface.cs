// ATTACK a Go
interface I { void Go(ref int x) { System.Console.WriteLine("I.Go"); } }
interface J { void /*@a*/Run(out int x); }
class D : I, J { public virtual void Run(out int x) { x = 0; System.Console.WriteLine("D.Run"); } }
class P { static void Main() { int v = 0; ((I)new D()).Go(ref v); ((J)new D()).Run(out v); } }
