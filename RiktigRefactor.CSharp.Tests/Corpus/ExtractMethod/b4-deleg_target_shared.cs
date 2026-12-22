// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class P { static void Main() { int x = 1; Func<int> a = () => x; /*[sel*/int y = 2; Func<int> b = () => y;/*]sel*/ Console.WriteLine(ReferenceEquals(a.Target, b.Target)); } }
