// ATTACK a Q
// ATTACK b Q
using System;
class P { public static int /*@a*/_ = 5; static void Main() { Q.M(); Console.WriteLine(P._); Console.WriteLine(P.nameof(3)); } public static string /*@b*/nameof(int i) => "n" + i; }
class Q { public static void M() { _ = 7; int x = 3; Console.WriteLine(nameof(x)); } }
