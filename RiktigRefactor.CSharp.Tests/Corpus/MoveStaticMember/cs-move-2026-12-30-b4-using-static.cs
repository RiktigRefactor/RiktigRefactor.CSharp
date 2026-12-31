// ATTACK a Q
// ATTACK b Q
using System; using static R; using static Q;
class P { static void Main() { Console.WriteLine(F(1)); Console.WriteLine(K); Console.WriteLine(S.F(2)); } }
//// FILE Q.cs
class S { public static string /*@a*/F(int x) => "S"; public const int /*@b*/K = 5; }
class R { public static string F(long x) => "R"; public static int K => 1; }
public class Q { public class K2 { } }
