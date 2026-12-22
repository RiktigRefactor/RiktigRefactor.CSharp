// ATTACK a M
interface I { void M(ref int x) { System.Console.WriteLine("I.M"); } }
struct S : I { public void /*@a*/N(out int x) { x = 0; System.Console.WriteLine("S.N"); } }
class P { static void Main() { int v = 0; ((I)new S()).M(ref v); new S().N(out v); } }
