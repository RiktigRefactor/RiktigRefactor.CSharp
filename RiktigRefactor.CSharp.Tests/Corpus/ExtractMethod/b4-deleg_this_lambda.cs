// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class P { int k = 3; Func<int> M() { /*[sel*/Func<int> f = () => k;/*]sel*/ return f; } static void Main() { var p = new P(); var a = p.M(); var b = p.M(); Console.WriteLine(a == b); Console.WriteLine(a.Target == p); } }
