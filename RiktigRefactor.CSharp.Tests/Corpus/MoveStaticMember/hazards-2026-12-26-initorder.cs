// ATTACK a T
// ATTACK b T
// ATTACK c T
// ATTACK d T
using System;
class Log { public static int Say(string s) { Console.WriteLine(s); return s.Length; } }
class S { public static int A = Log.Say("S.A"); public static int /*@a*/Read() { Console.WriteLine("body"); return A; } public static int /*@b*/Pure() { Console.WriteLine("pure"); return 1; } }
class T { public static int X = Log.Say("T.X"); }
class U { public static decimal /*@c*/D = 1.5m; public static readonly int /*@d*/N = 4; }
class P { static void Main() { try { Console.WriteLine(S.Pure()); Console.WriteLine(S.Read()); } catch (Exception e) { Console.WriteLine(e.GetType()); } Console.WriteLine(T.X); Console.WriteLine(U.D + U.N); } }
