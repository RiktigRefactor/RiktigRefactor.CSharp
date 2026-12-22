// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
[InterpolatedStringHandler] ref struct H { public H(int l, int f, bool cond, out bool ok) { ok = cond; } public void AppendLiteral(string s) { } public void AppendFormatted<T>(T t) { } }
class P { static int n; static int Exp() { n++; return n; }
    static void Log(bool c, string s) { Console.WriteLine("str"); }
    static void Log(bool c, [InterpolatedStringHandlerArgument("c")] H h) { Console.WriteLine("handler"); }
    static void Main() { Log(false, /*[sel*/$"x{Exp()}"/*]sel*/); Console.WriteLine(n); } }
