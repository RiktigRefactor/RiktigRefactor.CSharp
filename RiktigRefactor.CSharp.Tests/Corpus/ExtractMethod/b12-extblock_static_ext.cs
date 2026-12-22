// ATTACK sel Make
using System;
class C { public int M(int x) { int y = /*[sel*/x + 1/*]sel*/; return y; } public static string Run() => C.Make(1); }
static class E { extension(C) { public static string Make(long q) => "ext"; } }
class P { static void Main() { var c = new C(); Console.WriteLine(c.M(1) + C.Run()); } }
