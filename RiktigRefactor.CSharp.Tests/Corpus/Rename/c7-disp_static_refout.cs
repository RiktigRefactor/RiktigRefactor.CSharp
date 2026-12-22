// ATTACK a M
interface I { static virtual void M(ref int x) { System.Console.WriteLine("I.M"); } }
class D : I { public static void /*@a*/N(out int x) { x = 0; System.Console.WriteLine("D.N"); } }
class P { static void Call<T>() where T : I { int v = 0; T.M(ref v); } static void Main() { int v; Call<D>(); D.N(out v); } }
