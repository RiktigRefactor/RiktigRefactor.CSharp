// ATTACK a nameof
// ATTACK b nameof
using System;
class P { static string /*@a*/F(int i) => "f" + i; static void Main() { int x = 1; Func<int, string> /*@b*/g = i => "g"; string s = nameof(x); Console.WriteLine(s + F(2) + g(1)); } }
