// ATTACK a size
using System;
class P { static void F(int /*@a*/count, int other = 2) => Console.WriteLine(count * 10 + other); static void Main() { dynamic d = new P(); P.F(other: d.G(), count: 1); } int G() => 5; }
