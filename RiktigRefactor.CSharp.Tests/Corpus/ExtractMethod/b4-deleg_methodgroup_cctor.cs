// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class C { public static bool Same; static int Foo() => 1; static C() { Func<int>? prev = null; for (int i = 0; i < 2; i++) { /*[sel*/Func<int> f = Foo;/*]sel*/ Same = ReferenceEquals(f, prev); prev = f; } } }
class P { static void Main() { Console.WriteLine(C.Same); } }
