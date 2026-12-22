// ATTACK a v
// ATTACK b w
// ATTACK c u
// ATTACK d t
using System.Runtime.CompilerServices;
class P { const string K = "c3";
  static void C1(bool /*@a*/c1, [CallerArgumentExpression("c" + "1")] string? e = null) => System.Console.WriteLine(e ?? "null");
  static void C2(bool /*@b*/c2, [CallerArgumentExpression(@"c2")] string? e = null) => System.Console.WriteLine(e ?? "null");
  static void C3(bool /*@c*/c3, [CallerArgumentExpression(K)] string? e = null) => System.Console.WriteLine(e ?? "null");
  static void C4(bool /*@d*/c4, [CallerArgumentExpression("c\u0034")] string? e = null) => System.Console.WriteLine(e ?? "null");
  static void Main() { C1(1 + 1 == 2); C2(true); C3(false); C4(!true); } }
