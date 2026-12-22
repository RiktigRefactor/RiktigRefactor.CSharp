// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class Lazy { public static int X = Init(); static int Init() { Console.WriteLine("init"); return 5; } }
class P { static void M(bool b) { Console.WriteLine("before"); if (b) { /*[sel*/int v = Lazy.X; Console.WriteLine(v);/*]sel*/ } Console.WriteLine("end"); } static void Main() { M(false); M(true); } }
