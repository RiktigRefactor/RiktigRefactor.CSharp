// ATTACK sel Extracted
using System;
class P { static void Main() { int a = 1; string b = "x"; /*[sel*/var t = (a, b); var u = (t, n: 2);/*]sel*/ Console.WriteLine(t.a + t.b + u.t.a + u.n); } }
