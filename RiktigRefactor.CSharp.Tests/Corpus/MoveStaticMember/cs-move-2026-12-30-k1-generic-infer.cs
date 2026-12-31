// ATTACK a Q
// ATTACK b Q
using System;
class P { public static string /*@a*/F<T>(T a, Func<T, string> f) => f(a); public static string /*@b*/G<T>(T a) where T : struct => "S"; public static string G<T>(T a, int i = 0) where T : class => "C"; static void Main() { Console.WriteLine(F(1, x => x + "i") + G(1) + G("s")); } }
class Q { public static string F<T>(object a, Func<T, string> f) => "Q"; }
