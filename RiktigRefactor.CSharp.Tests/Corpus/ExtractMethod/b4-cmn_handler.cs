// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
[InterpolatedStringHandler] ref struct H { public string who; public H(int l, int f, [CallerMemberName] string m = "") { who = m; } public void AppendLiteral(string s) { } public void AppendFormatted<T>(T t, [CallerMemberName] string m = "") { who += m; } }
class P { static string Use(H h) => h.who; static void Main() { int a = 1; /*[sel*/string s = Use($"x{a}");/*]sel*/ Console.WriteLine(s); } }
