// ATTACK sel Total
using System;
class C { public int M(int x) { int y = /*[sel*/x + 1/*]sel*/; return y; } public int v = 4; }
class D { public static string Run(C c) => "" + c.Total; }
static class E { extension(C c) { public int Total => c.v * 2; } }
class P { static void Main() { var c = new C(); Console.WriteLine(c.M(1) + D.Run(c)); } }
