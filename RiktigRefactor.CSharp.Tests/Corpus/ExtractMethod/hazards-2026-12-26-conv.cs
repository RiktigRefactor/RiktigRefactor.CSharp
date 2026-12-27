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
// ATTACK m Pulled
// ATTACK n Pulled
// ATTACK o Pulled
// ATTACK p Pulled
// ATTACK q Pulled
// ATTACK r Pulled
using System; using System.Collections.Generic;
class P { static string O(object o) => o.GetType().Name; static string L(long x) => "long"; static string L(double x) => "double";
 static void Main() { bool c = DateTime.Now.Year > 0; byte b = /*[a*/c ? (byte)1 : (byte)2/*]a*/; Console.WriteLine(b); object o = /*[b*/c ? 1 : 2.0/*]b*/; Console.WriteLine(o.GetType()); long l = /*[c*/c ? 1 : 2/*]c*/; Console.WriteLine(O(/*[d*/l + 0/*]d*/)); Console.WriteLine(L(/*[e*/b + 1/*]e*/)); int[] ar = /*[f*/[1, b, 3]/*]f*/; Console.WriteLine(ar.Length); Console.WriteLine(/*[g*/ar[..2].Length/*]g*/); FormattableString fs = /*[h*/$"{b}x"/*]h*/; Console.WriteLine(fs.Format); Console.WriteLine((/*[i*/b switch { 1 => 1, _ => 2L }/*]i*/).GetType()); IEnumerable<object> eo = /*[j*/new List<string>()/*]j*/; Console.WriteLine(eo.GetType()); Func<int, long> f = /*[k*/x => x + b/*]k*/; Console.WriteLine(f(1)); Delegate d = /*[l*/(int x) => x + 1/*]l*/; Console.WriteLine(d.GetType()); float r = 0.1f; Console.WriteLine((double)(/*[m*/r * r/*]m*/) == (double)r * r); IntPtr p = /*[n*/(nint)b + 1/*]n*/; Console.WriteLine(p); dynamic dy = 3; Console.WriteLine(O(/*[o*/(long)b/*]o*/)); Console.WriteLine(dy + /*[p*/(b + 1)/*]p*/); object nul = /*[q*/(int?)b/*]q*/; Console.WriteLine(nul.GetType()); Console.WriteLine((/*[r*/c ? b : (int?)null/*]r*/)?.ToString()); } }
