// ATTACK sel Bump
using System;
class C { public int M(int x) { int y = /*[sel*/x + 1/*]sel*/; return y + this.Total; } public int v = 4; public string Run() { return Describe(2); } string Describe(int q) => "inst" + this.Bump(q); }
static class E { extension(C c) { public int Total => c.v * 2; public int Bump(long q) => (int)q + c.v; } }
class P { static void Main() { var c = new C(); Console.WriteLine(c.M(1) + c.Run()); } }
