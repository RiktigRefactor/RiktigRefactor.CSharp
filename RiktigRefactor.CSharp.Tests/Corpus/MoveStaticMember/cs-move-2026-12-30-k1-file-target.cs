// ATTACK a Q
// ATTACK b Q
using System;
class P { public static int /*@a*/F() => 1; public static int /*@b*/X = 2; static void Main() => Console.WriteLine(F() + X + R.H()); }
file class Q { }
//// FILE Q.cs
class Q { public static int F() => 9; } class R { public static int H() => Q.F(); }
