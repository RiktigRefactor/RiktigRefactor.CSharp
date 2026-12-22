// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class P { static void Main() { Func<int>? prev = null; for (int i = 0; i < 2; i++) { Func<int> f = /*[sel*/() => 1/*]sel*/; Console.WriteLine(ReferenceEquals(f, prev)); prev = f; } } }
