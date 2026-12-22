// ATTACK a Zeta
partial class P { static int a = Log("P.cs"); public static int Log(string s) { System.Console.WriteLine(s); return 1; } static void Main() { System.Console.WriteLine(Alpha.X); } }
//// FILE Alpha.cs
partial class /*@a*/Alpha { public static int X = P.Log("Alpha"); }

//// FILE Mid.cs
partial class Alpha { public static int Y = P.Log("Mid"); }

