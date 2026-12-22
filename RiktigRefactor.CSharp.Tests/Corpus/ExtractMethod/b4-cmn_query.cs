// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class Src { public string Select<T>(Func<int, T> f, [CallerMemberName] string m = "") => m; }
class P { static void Main() { var src = new Src(); /*[sel*/string s = from x in src select x + 1;/*]sel*/ Console.WriteLine(s); } }
