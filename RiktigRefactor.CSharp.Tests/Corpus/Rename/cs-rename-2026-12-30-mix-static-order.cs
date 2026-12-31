// ATTACK a B
// ATTACK b AA
using System;
class P { static int Log(string s) { Console.WriteLine(s); return 1; } static int /*@a*/Z = Log("z"); static int C = Log("c"); static void Main() { Console.WriteLine(new /*@b*/Q().X); } } class Q { static Q() => Console.WriteLine("q"); public int X = 1; }
