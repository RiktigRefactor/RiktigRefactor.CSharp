// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
// ATTACK f Pulled
// ATTACK g Pulled
// ATTACK h Pulled
// ATTACK i Pulled
// ATTACK j Pulled
// ATTACK k Pulled
// ATTACK l Pulled
using System; using System.Collections.Generic; using System.Runtime.CompilerServices;
class P { static string O(ReadOnlySpan<char> s) => "span"; static string O(string s) => "str"; static string O(object s) => "obj"; static string P1(int x) => "int"; static string P1(int? x) => "int?"; static string P1(long x) => "long"; static string D(IEnumerable<int> x) => "enum"; static string D(int[] x) => "arr"; static string D(ReadOnlySpan<int> x) => "ros"; static string Rf(in int x) => "in"; static string Rf(long x) => "val"; static string Nm<T>(T x) => typeof(T).Name; static string E(DayOfWeek d) => "day"; static string E(int i) => "i";
 static void Main() { string s = "x"; int i = 1; int? n = 2; int[] a = { 1 }; short sh = 3; Console.WriteLine(O(/*[a*/s + "y"/*]a*/)); Console.WriteLine(O(/*[b*/s.AsSpan()/*]b*/)); Console.WriteLine(P1(/*[c*/n ?? 3/*]c*/)); Console.WriteLine(P1(/*[d*/n + 1/*]d*/)); Console.WriteLine(D(/*[e*/a[..1]/*]e*/)); Console.WriteLine(Rf(/*[f*/i + 0/*]f*/)); Console.WriteLine(Nm(/*[g*/sh + sh/*]g*/)); Console.WriteLine(E(/*[h*/DateTime.MinValue.DayOfWeek + 1/*]h*/)); Console.WriteLine(Nm(/*[i*/(i, s)/*]i*/)); Console.WriteLine(Nm(/*[j*/new { i, s }/*]j*/).Length); Console.WriteLine(P1(/*[k*/sh/*]k*/)); Console.WriteLine(Nm(/*[l*/a.Length > 0 ? sh : i/*]l*/)); } }
