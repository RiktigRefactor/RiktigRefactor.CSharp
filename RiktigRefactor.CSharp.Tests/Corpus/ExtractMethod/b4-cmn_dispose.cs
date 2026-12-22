// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
ref struct L { public void Dispose([CallerMemberName] string m = "") { Console.WriteLine("disp " + m); } }
class P { static void Main() { /*[sel*/using (new L()) { }/*]sel*/ Console.WriteLine("x"); } }
