// ATTACK a Q
using System;
class P { static void Main() { Console.WriteLine(new R(1).X); Console.WriteLine(B.X); } }
record B { public static int /*@a*/X { get; set; } = 5; } 
record R(long Y) : B { public new long X => Y; }
class Q { }
