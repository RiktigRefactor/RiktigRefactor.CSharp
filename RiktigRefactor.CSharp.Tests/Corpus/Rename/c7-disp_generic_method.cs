// ATTACK a M
interface I { void M<T>(T x) where T : class { System.Console.WriteLine("I.M"); } }
class D : I { public void /*@a*/N<U>(U x) where U : class { System.Console.WriteLine("D.N"); } }
class P { static void Main() { ((I)new D()).M(""); new D().N(""); } }
