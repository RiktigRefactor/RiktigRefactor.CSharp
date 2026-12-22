// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
[InterpolatedStringHandler] ref struct H { public H(int l, int f) { } public void AppendLiteral(string s) { } public void AppendFormatted<T>(T t) { } }
class P { static void Log(H h) { Console.WriteLine("handler"); }
    static void Main() { int a = 1; Log(/*[sel*/$"x{a}"/*]sel*/); } }
