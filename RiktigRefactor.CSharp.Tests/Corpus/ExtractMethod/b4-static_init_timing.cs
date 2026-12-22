// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class Lazy { public static int X = Init(); static int Init() { Console.WriteLine("init"); return 5; } }
class P { static void Main() { Console.WriteLine("before"); /*[sel*/int v = Lazy.X;/*]sel*/ Console.WriteLine(v); } }
