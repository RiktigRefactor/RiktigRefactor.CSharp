// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
// ATTACK f Pulled
// ATTACK g Pulled
using System; using System.Text;
class P { static string N(int k) { /*[a*/string s = "a" + k; string t = "b" + "c";/*]a*/ return ReferenceEquals(t, "bc") + s; } static string Q(string z) => /*[b*/z + "x" + 1/*]b*/ + 2; static string R(char c, int i) => /*[c*/c + i/*]c*/ + "s"; static string T(char c, int i) => "s" + /*[d*/c + i/*]d*/; static object B(int i) => /*[e*/(object)i/*]e*/; static string U(string a, string b) => /*[f*/a + b/*]f*/ + null; static bool V(object a, object b) => /*[g*/a == b/*]g*/;
 static void Main() { Console.WriteLine(N(1)); Console.WriteLine(Q("q")); Console.WriteLine(R('a', 1)); Console.WriteLine(T('a', 1)); Console.WriteLine(ReferenceEquals(B(1), B(1))); Console.WriteLine(U("a", "b")); Console.WriteLine(V(1, 1)); } }
