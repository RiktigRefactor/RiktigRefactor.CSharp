// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class L : System.Collections.IEnumerable { public List<string> who = new(); public void Add(int x, [CallerMemberName] string m = "") { who.Add(m); } public System.Collections.IEnumerator GetEnumerator() => who.GetEnumerator(); }
class P { static void Main() { /*[sel*/var l = new L { 1, 2 };/*]sel*/ Console.WriteLine(string.Join(",", l.who)); } }
