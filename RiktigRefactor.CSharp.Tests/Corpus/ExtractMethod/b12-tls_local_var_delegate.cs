// ATTACK sel Helper
using System;
Func<long, string> Helper = x => "deleg";
Console.WriteLine(Helper(1));
Console.WriteLine(Program.M(1));
partial class Program { public static int M(int x) { return /*[sel*/x + 1/*]sel*/; } }
