// ATTACK a Q
using System;
class P { public static object /*@a*/_ = "s"; static void Main() { Z.M(); Console.WriteLine(P._); } }
class Q { } class Z : Q { public static void M() { _ = "z"; (_, var y) = ("t", 2); int.TryParse("1", out _); Console.WriteLine(3 is var _); } }
