// ATTACK a Q
using System;
class P { static void Main() { Console.WriteLine(new R(1)); Console.WriteLine(B.X); } }
record B { public static int /*@a*/X = 5; } record R(int Y) : B;
class Q { }
