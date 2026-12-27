// ATTACK a Pulled
using System; using System.Collections.Generic; using System.Linq;
class P { int f = 1; void T(Delegate d) => Console.WriteLine(ReferenceEquals(d.Target, this)); static void Eq(object a, object b) => Console.WriteLine(Equals(a, b)); static void Use(Func<int> u) => Console.WriteLine(u());
 static void Main() { new P().Go(5, 0); }
 void Go(int p, int z) { Func<int> t = () => f; int k = 3; Console.WriteLine(/*[a*/new[] { 1, 3 }.Count(x => x == k)/*]a*/); T(t); }
}
