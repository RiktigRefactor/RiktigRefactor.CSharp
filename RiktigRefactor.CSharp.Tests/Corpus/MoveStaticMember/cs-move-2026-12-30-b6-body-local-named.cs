// ATTACK a Q
// ATTACK b Q
using System;
class P { internal static int Z = 1; internal static int H(int i) => i; public static int /*@a*/F(int P) { int Q = Z; var r = H(P) + Q; return r; } public static int /*@b*/Fact(int n) => n < 2 ? 1 : n * Fact(n - 1) + global::P.Fact(1); static void Main() { Console.WriteLine(F(2) + Fact(5)); } }
class Q { }
