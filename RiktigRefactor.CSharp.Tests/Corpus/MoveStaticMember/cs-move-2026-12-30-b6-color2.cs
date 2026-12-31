// ATTACK a Q
// ATTACK b Q
using System;
class P { public static int /*@a*/F() => 1; public static int /*@b*/X = 1; }
class M { object Q { get { Console.WriteLine("get"); return null!; } } int T() { P.X = 2; return P.F() + P.X; } static void Main() { Console.WriteLine(new M().T()); } }
class Q { }
