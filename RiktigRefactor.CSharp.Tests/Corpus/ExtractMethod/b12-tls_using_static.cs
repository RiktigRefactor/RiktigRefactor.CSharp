// ATTACK sel Helper
using System;
using static Util;
Console.WriteLine(Helper(1));
Console.WriteLine(Program.M(1));
static class Util { public static string Helper(long x) => "util"; }
partial class Program { public static int M(int x) { return /*[sel*/x + 1/*]sel*/; } }
