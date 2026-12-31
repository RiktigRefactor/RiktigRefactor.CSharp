// ATTACK a B
using System;
class P { public static int /*@a*/X = 5; static void Main() { Console.WriteLine(new R(1)); Console.WriteLine(X); } }
record B; record R(int X) : B;
