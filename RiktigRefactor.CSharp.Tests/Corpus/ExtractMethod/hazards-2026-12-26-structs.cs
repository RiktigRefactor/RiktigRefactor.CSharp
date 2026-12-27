// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
// ATTACK f Pulled
// ATTACK g Pulled
// ATTACK h Pulled
// ATTACK i Pulled
using System; using System.Collections.Generic;
struct M { public int N; public int Bump() => ++N; public override string ToString() { N++; return "" + N; } public int this[int i] => N += i; public M Self => this; }
class C { public M F; public readonly M R; public M Pr { get; set; } public M[] Arr = new M[1];
 public string Go() { M l = default; /*[a*/l.Bump(); int z = l.N;/*]a*/ Console.WriteLine(l.N + z); /*[b*/F.Bump(); int y = F.N;/*]b*/ Console.WriteLine(F.N + y); Console.WriteLine(/*[c*/R.Bump() + R.N/*]c*/); Console.WriteLine(/*[d*/Arr[0].Bump() + Arr[0].N/*]d*/); Console.WriteLine(/*[e*/Pr.Bump()/*]e*/ + Pr.N); Console.WriteLine(/*[f*/$"{l}{l}"/*]f*/ + l.N); Console.WriteLine(/*[g*/l[2]/*]g*/ + l.N); Console.WriteLine(/*[h*/l.Self/*]h*/.Bump() + l.N); return "" + /*[i*/F/*]i*/.Bump() + F.N; } }
class P { static void Main() => Console.WriteLine(new C().Go()); }
