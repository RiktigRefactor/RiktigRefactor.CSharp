// ATTACK a _
// ATTACK b _
class P { static void Main() { System.Func<int,int,int> f = (/*@a*/p, _) => p + 1; System.Console.WriteLine(f(1,2)); int /*@b*/q = 3; System.Func<int,int> g = _ => q; System.Console.WriteLine(g(10)); } }
