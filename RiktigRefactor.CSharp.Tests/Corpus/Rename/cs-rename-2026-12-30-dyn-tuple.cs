// ATTACK a b
using System;
class P { static (int /*@a*/a, int c) F() => (1, 2); static void Main() { dynamic d = F(); Console.WriteLine(d.Item1); Console.WriteLine(F().a); } }
