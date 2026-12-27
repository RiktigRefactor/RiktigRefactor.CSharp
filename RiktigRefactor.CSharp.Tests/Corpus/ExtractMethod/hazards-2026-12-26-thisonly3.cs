// ATTACK a Pulled
using System; using System.Collections.Generic; using System.Linq;
class P { int f = 1; void T(Delegate d) => Console.WriteLine(ReferenceEquals(d.Target, this)); static void Eq(object a, object b) => Console.WriteLine(Equals(a, b)); static void Use(Func<int> u) => Console.WriteLine(u());
 static void Main() { new P().Go(5, 0); }
 void Go(int p, int z) { var l = new List<Func<int>>(); for (int i = 0; i < 2; i++) { /*[a*/int k = i * 2; Func<int> o = () => k; Use(o); l.Add(() => f);/*]a*/ } Eq(l[0], l[1]); T(l[0]); }
}
