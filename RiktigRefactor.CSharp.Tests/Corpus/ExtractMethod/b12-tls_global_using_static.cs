// ATTACK sel Helper
using System;
partial class Program { public static int M(int x) { return /*[sel*/x + 1/*]sel*/; } }
public static class Util { public static string Helper(long x) => "util"; }
//// FILE G.cs
global using static Util;
//// FILE Top.cs
using System;
Console.WriteLine(Helper(1));
Console.WriteLine(Program.M(1));
