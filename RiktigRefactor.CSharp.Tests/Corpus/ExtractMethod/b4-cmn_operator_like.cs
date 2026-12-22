// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class L { public string who = ""; public L Add2(int x, [CallerMemberName] string m = "") { who += m; return this; } }
class P { string Prop { get { var l = new L(); /*[sel*/l.Add2(1);/*]sel*/ return l.who; } } static void Main() { Console.WriteLine(new P().Prop); } }
