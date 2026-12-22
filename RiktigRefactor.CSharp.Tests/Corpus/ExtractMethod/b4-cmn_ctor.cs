// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class L { public string who; public L([CallerMemberName] string m = "") { who = m; } }
class P { static void Main() { /*[sel*/L l = new();/*]sel*/ Console.WriteLine(l.who); } }
