// ATTACK a tmp
using System;
class P { void F(int /*@a*/a, int b = 7) => Console.WriteLine(a * 10 + b); static void Main() { dynamic d = new P(); try { d.F(b: 1, a: 2); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
