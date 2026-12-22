// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using L = System.Collections.Generic.List<(int a, string b)>;
using unsafe IP = int*;
namespace N1 { class Thing { public int v = 1; } }
namespace N2 { class Thing { public int v = 2; } }
class P { static N1.Thing A() => new(); static N2.Thing B() => new();
  static void Main() { var l = new L { (1, "x") }; var a = A(); var b = B(); /*[sel*/int n = l[0].a + a.v + b.v; var a2 = a; var b2 = b; var l2 = l;/*]sel*/ Console.WriteLine(n + a2.v + b2.v + l2[0].b); } }
