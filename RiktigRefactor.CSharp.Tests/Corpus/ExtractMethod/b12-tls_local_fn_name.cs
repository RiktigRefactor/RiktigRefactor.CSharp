// ATTACK sel Helper
using System;
Console.WriteLine(Helper(1));
Console.WriteLine(Program.M(1));
static string Helper(long x) => "local";
partial class Program { public static int M(int x) { return /*[sel*/x + 1/*]sel*/; } }
