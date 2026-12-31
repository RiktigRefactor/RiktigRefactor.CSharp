// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
class P { public static string /*@a*/F(int x) => "P"; public static string /*@b*/G(params int[] x) => "PG"; public static string /*@c*/H(Func<int> f) => "PH"; public static string /*@d*/J(string s, int o = 1) => "PJ";
 static void Main() { Console.WriteLine(F(1) + G(1) + H(() => 1) + J("")); Console.WriteLine(Q.F(1) + Q.G(1, 2) + Q.H(() => throw new Exception()) + Q.J(null!)); } }
class Q { public static string F(long x) => "Q"; public static string G(params object[] x) => "QG"; public static string H(Action f) => "QH"; public static string J(object s) => "QJ"; }
