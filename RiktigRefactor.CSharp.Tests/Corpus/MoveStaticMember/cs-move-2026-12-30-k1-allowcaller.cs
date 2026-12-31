// ATTACK a Q --allow-caller-info-changes
// ATTACK b Q --allow-caller-info-changes
using System; using System.Runtime.CompilerServices;
class P { public static string W(int x, [CallerArgumentExpression("x")] string e = "", [CallerMemberName] string m = "") => e.Length + m; public static int /*@a*/K => 3; public static string /*@b*/F() => W(K); static void Main() { Console.WriteLine(W(1 + 2) + F()[^1]); Console.WriteLine(W(K)[1..]); } }
class Q { }
