// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
// ATTACK g Pulled
using System; using System.Collections.Generic; using System.Linq;
class P { int f = 1; static int s = 2; static void Sh(string n, bool b) => Console.WriteLine(n + b);
 static Func<int> A(int k) { /*[a*/Func<int> x = () => s; Func<int> y = () => s;/*]a*/ Sh("same target ", ReferenceEquals(x.Target, y.Target)); return x; }
 static Func<int> Mk() => /*[b*/() => s/*]b*/; static Func<int> Mg() { /*[c*/Func<int> g = M; Console.WriteLine(g());/*]c*/ return g; } static int M() => 5;
 Func<int> Mi() { /*[d*/Func<int> g = I; int q = g();/*]d*/ return g; } int I() => f;
 static List<Func<int>> L(int n) { var l = new List<Func<int>>(); for (int i = 0; i < n; i++) { /*[e*/l.Add(() => s); l.Add(M);/*]e*/ } return l; }
 static List<Func<int>> C(int n) { var l = new List<Func<int>>(); for (int i = 0; i < n; i++) { int j = i; /*[g*/Func<int> z = () => j; l.Add(z); l.Add(z);/*]g*/ } return l; }
 static void Main() { Sh("", A(1) == A(2)); Sh("", Mk() == Mk()); Sh("", ReferenceEquals(Mg(), Mg())); var p = new P(); Sh("", p.Mi() == p.Mi()); var l = L(2); Sh("", l[0] == l[2]); Sh("", ReferenceEquals(l[1], l[3])); var c = C(2); Sh("", c[0] == c[1]); Sh("", c[0] == c[2]); Console.WriteLine(c.Sum(q => q())); } }
