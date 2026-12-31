// ATTACK a size
using System;
class P { void F(int /*@a*/count) => Console.WriteLine(count); static void Main() { dynamic d = new P(); d.F(count: 1); } }
