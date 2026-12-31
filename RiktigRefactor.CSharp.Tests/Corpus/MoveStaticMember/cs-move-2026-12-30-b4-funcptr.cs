// ATTACK a Q
using System;
unsafe class P { public static int /*@a*/F(int x) => x + 1; static void Main() { delegate*<int, int> p = &F; delegate*<int, int> q = &P.F; Console.WriteLine(p(1) + " " + (p == q)); } }
class Q { }
