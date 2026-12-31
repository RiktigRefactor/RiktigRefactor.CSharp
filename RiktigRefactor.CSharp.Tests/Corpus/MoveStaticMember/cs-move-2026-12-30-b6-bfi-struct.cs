// ATTACK a Q
// ATTACK b Q2
using System;
struct P { internal static int X = Lg.W("P.X"); public int V; public static P /*@a*/F() { Console.WriteLine("F"); return new P { V = 1 }; } public static int /*@b*/G(P p) => p.V; }
struct Q { internal static int Y = Lg.W("Q.Y"); } class Q2 { internal static int Y = Lg.W("Q2.Y"); }
class Lg { public static int W(string s) { Console.WriteLine("init " + s); return 1; } }
class M { static void Main() { Console.WriteLine(P.G(P.F())); } }
