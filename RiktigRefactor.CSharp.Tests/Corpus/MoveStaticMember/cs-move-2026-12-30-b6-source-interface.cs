// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
interface I { static int /*@a*/F() => G() + X; internal static int G() => 2; static int /*@b*/X = 5; const int /*@c*/K = 6; static int /*@d*/R { get; set; } }
class P { static void Main() { I.R = 3; Console.WriteLine(I.F() + I.X + I.K + I.R + Q.F(1L)); } }
class Q { public static int F(long x) => 9; }
