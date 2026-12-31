// ATTACK a Q
// ATTACK b Q
using System;
file class T { public static int X = 3; }
class P { public static int /*@a*/F() => T.X; public static int /*@b*/G() => 2; static void Main() => Console.WriteLine(F() + G() + Q.H()); }
//// FILE Q.cs
file class T { public static int X = 30; }
class Q { public static int H() => T.X; }
