// ATTACK a Pulled
using System; using System.Collections.Generic; using System.Linq;
class P { int f = 1; void T(Delegate d) => Console.WriteLine(ReferenceEquals(d.Target, this)); static void Eq(object a, object b) => Console.WriteLine(Equals(a, b)); static void Use(Func<int> u) => Console.WriteLine(u());
 static void Main() { new P().Go(5, 0); }
 void Go(int p, int z) { { int k = 2; /*[a*/Func<int> t = () => f; T(t);/*]a*/ Func<int> o = () => k + f; Use(o); } }
}
