// ATTACK a Q
// ATTACK b Q
using System;
class P { public static int /*@a*/F(object o) => 1; public static int /*@b*/X => 2; static void Main() => Console.WriteLine(F(1) + X + Q.F(1) + Q.X); }
class Q { } static class E { extension(Q) { public static int F(int i) => 10; public static int X => 20; } }
