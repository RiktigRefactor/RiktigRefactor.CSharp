// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
class P { internal static int X = Lg.W("P.X"); public static void /*@a*/F(bool b) { Console.WriteLine("F" + b); if (b) Console.WriteLine(X); } public static void /*@b*/G() { Console.WriteLine("G"); for (int i = 0; i < 2; i++) { if (i == 1) Console.WriteLine(Q.Y); Console.WriteLine(i); } } public static int /*@c*/H { get { Console.WriteLine("H"); try { return Q.Y + X; } finally { Console.WriteLine("fin"); } } } }
class Q { internal static int Y = Lg.W("Q.Y"); }
class Lg { public static int W(string s) { Console.WriteLine("init " + s); return 1; } }
class M { static void Main() { P.F(false); P.G(); P.F(true); Console.WriteLine(P.H); } }
