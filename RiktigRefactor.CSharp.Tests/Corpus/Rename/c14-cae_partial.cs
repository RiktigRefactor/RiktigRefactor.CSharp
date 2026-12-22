// ATTACK a c
// ATTACK b d
using System.Runtime.CompilerServices;
partial class P { static partial void M(bool /*@a*/cond, [CallerArgumentExpression("cond")] string? e = null); static partial void M(bool cond, string? e) => System.Console.WriteLine(e ?? "null");
  static partial void N(bool cond2, string? e = null); static partial void N(bool /*@b*/cond2, [CallerArgumentExpression("cond2")] string? e) => System.Console.WriteLine(e ?? "null");
  static void Main() { M(1 == 1); N(2 == 2); } }
//// FILE Other.cs
partial class P { }

