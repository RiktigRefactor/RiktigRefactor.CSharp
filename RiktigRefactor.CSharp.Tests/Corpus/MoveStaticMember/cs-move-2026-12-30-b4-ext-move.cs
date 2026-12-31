// ATTACK a A.Q
// ATTACK b A.Q
// ATTACK c A.Q
// ATTACK d A.Q
using System; using A;
static class P { public static string /*@a*/M(this int x) => "Pint"; public static string /*@b*/N(this string s) => "PN"; public static string /*@c*/T<T1>(this T1 s) where T1 : struct => "PT"; public static string /*@d*/U(this ref int s) => "PU"; static void Main() { Console.WriteLine(1.M() + "a".N() + 3.T()); int i = 1; Console.WriteLine(i.U()); Func<string> f = "x".N; Console.WriteLine(f()); } }
namespace A { static class Q { public static string M(this long x) => "Qlong"; public static string N(this object s) => "QN"; public static string T(this object s) => "QT"; } }
