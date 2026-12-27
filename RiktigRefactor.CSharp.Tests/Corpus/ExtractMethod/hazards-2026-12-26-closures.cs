// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
using System; using System.Collections.Generic; using System.Linq;
class P { int f = 1; static void Main() => new P().Go(); void Go() { int k = 2; /*[a*/Func<int> a = () => f; Func<int> b = () => f;/*]a*/ Console.WriteLine(a() + b()); Console.WriteLine(ReferenceEquals(a.Target, this)); var l = new List<Func<int>>(); for (int i = 0; i < 2; i++) { /*[b*/int j = i; l.Add(() => j++);/*]b*/ l.Add(l[^1]); } Console.WriteLine(l.Sum(q => q())); /*[c*/int Loc(int z) => z + k; Console.WriteLine(Loc(3));/*]c*/ k = 9; Func<int, int> st = /*[d*/static z => z * 2/*]d*/; Console.WriteLine(st(3)); Console.WriteLine(st.Target != null); Action m1 = /*[e*/Go2/*]e*/; Action m2 = Go2; Console.WriteLine(m1 == m2); } void Go2() { } }
