// ATTACK sel Helper
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class C { public int M(int x) { int y = /*[sel*/x + 1/*]sel*/; return y; } }
class P { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Helper")] extern static int CallHelper(C c, int x);
    static void Main() { Console.WriteLine(new C().M(1)); try { Console.WriteLine(CallHelper(new C(), 5)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } } }
