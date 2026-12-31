// ATTACK a Max
using System;
using static Q;
static class Q { public static long /*@a*/F(byte a, int b) => 0; public static int Max(int a, int b) => 7; }
class P { static void Main() { byte b = 1; Console.WriteLine(Max(b, 2)); Console.WriteLine(F(1, 2)); } }
