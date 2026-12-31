// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
class P { public const double /*@a*/D = 0.1 + 0.2; public const float /*@b*/F = 1f / 3; public const decimal /*@c*/M = 1.10m; public const char /*@d*/C = '\u2028'; static void Main() { Console.WriteLine(D == 0.3); Console.WriteLine(F * 3); Console.WriteLine(M); Console.WriteLine((int)C + 1); object o = M; Console.WriteLine(o is 1.1m); byte b = (byte)'a'; Console.WriteLine(b + C); } }
class Q { }
