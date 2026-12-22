// ATTACK sel Helper
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class C : System.Dynamic.DynamicObject {
    public override bool TryInvokeMember(System.Dynamic.InvokeMemberBinder b, object?[]? a, out object? r) { r = "dyn:" + b.Name; return true; }
    public void M() { int x = 4; int y = /*[sel*/x + 1/*]sel*/; dynamic d = this; Console.WriteLine((string)d.Hel\u0070er(y)); } }
class P { static void Main() { new C().M(); } }
