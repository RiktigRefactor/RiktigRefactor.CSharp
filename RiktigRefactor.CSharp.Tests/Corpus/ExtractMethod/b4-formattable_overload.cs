// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class P { static void L(object o) { Console.WriteLine(o.GetType().Name.StartsWith("Concrete") ? "F" : "S"); } static void L(IFormattable o) { Console.WriteLine("IF"); }
    static void Main() { int a = 1; L(/*[sel*/$"x{a}"/*]sel*/); } }
