// ATTACK a Q --widen-accessibility
// ATTACK b Q --widen-accessibility
using System;
class P { public static int X { get; private set; } = 3; public static void /*@a*/F() => X++; public static int /*@b*/Y { get; private set; } = 1; public static void G() => Y = 5; }
class Q { }
class M { static void Main() { P.F(); P.G(); Console.WriteLine(P.X + P.Y); } }
