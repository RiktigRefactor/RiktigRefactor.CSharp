// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class L { public string this[int i, [CallerMemberName] string m = ""] => m; }
class P { static void Main() { var l = new L(); /*[sel*/string s = l[0];/*]sel*/ Console.WriteLine(s); } }
