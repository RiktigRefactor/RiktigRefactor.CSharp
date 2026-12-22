// ATTACK a M
interface I { void M((int a, int b) x) { System.Console.WriteLine("I.M"); } }
class D : I { public void /*@a*/N((int c, int d) x) { System.Console.WriteLine("D.N"); } }
class P { static void Main() { ((I)new D()).M((1, 2)); new D().N((1, 2)); } }
