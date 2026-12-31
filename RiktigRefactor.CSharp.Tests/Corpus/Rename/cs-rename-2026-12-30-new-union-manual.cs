// ATTACK a Value
// ATTACK b Vv
// ATTACK c HasValue
// ATTACK d TryGetValue
using System;
using System.Runtime.CompilerServices;
[Union] struct U { object? v; public U(string s) { v = s; } public U(int i) { v = i; } public object? /*@b*/Value => v; public object? /*@a*/Z => null; public bool /*@c*/H => false; public bool /*@d*/T(out string s) { s = "no"; return true; } }
class P { static void Main() { U u = "x"; Console.WriteLine(u is string s ? s : "?"); } }
namespace System.Runtime.CompilerServices { }
