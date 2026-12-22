// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class P { static int X = Init(); static int Init() { Console.WriteLine("init"); return 5; } 
   int inst = 1;
   void M() { Console.WriteLine("m"); int a = 2; int b = /*[sel*/a * 3/*]sel*/; Console.WriteLine(b); }
   static void Main() { new P().M(); } }
