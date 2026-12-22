// ATTACK sel Extracted
using System;
class C { public int v = 4; public int M(int x) { /*[sel*/int y = x + this.Total + C.Make(x) + this.Bump(1);/*]sel*/ return y; } }
static class E { extension(C c) { public int Total => c.v * 2; public int Bump(long q) => (int)q + c.v; public static int Make(long q) => 7; } }
class P { static void Main() { var c = new C(); Console.WriteLine(c.M(1)); } }
