// ATTACK sel args
using System;
Console.WriteLine(args.Length);
Console.WriteLine(Program.M(1));
partial class Program { public static int M(int x) { return /*[sel*/x + 1/*]sel*/; } }
