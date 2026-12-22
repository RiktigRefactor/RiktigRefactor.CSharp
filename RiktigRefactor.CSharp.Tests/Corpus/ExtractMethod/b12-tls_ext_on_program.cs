// ATTACK sel Helper
using System;
Console.WriteLine(new Program().Helper(1));
Console.WriteLine(Program.M(1));
static class E { public static string Helper(this Program p, long x) => "ext"; }
partial class Program { public static int M(int x) { return /*[sel*/x + 1/*]sel*/; } }
