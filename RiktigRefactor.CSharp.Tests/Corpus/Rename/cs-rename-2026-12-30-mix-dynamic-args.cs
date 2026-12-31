// ATTACK a x
// ATTACK b h
using System;
class P { static int F(int /*@a*/a, int b) => a - b; static void Main() { dynamic /*@b*/d = 3; Console.WriteLine(F(d, 1)); Console.WriteLine(F(b: 1, a: 3)); } }
