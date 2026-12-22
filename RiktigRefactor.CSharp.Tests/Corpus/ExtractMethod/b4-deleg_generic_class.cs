// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class G<T> { public static Func<int> M() { /*[sel*/Func<int> f = () => 1;/*]sel*/ return f; } }
class P { static void Main() { Console.WriteLine(ReferenceEquals(G<int>.M(), G<string>.M())); } }
