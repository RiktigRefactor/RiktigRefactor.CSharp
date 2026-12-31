// ATTACK a Q
// ATTACK b Q
using System;
class P { internal static int X = Lg.W("P.X"); public static int /*@a*/F() { Console.WriteLine("F"); return X; } public static int /*@b*/G() { try { return Q.Y; } catch (TypeInitializationException e) { Console.WriteLine(e.TypeName + e.InnerException!.Message); return 1; } } }
class Q { internal static int Y = Lg.W("Q.Y"); }
class Lg { public static int W(string s) { Console.WriteLine("init " + s); throw new Exception("x"); } }
class M { static void Main() { try { P.F(); } catch (Exception e) { Console.WriteLine(e.Message); } Console.WriteLine(P.G()); } }
