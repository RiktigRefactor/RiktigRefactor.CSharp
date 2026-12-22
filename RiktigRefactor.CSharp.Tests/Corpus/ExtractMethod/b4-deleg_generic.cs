// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class P { static Func<int> M<T>() { /*[sel*/Func<int> f = () => 1;/*]sel*/ return f; } static void Main() { Console.WriteLine(ReferenceEquals(M<int>(), M<string>())); } }
