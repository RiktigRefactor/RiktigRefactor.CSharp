// ATTACK a Q
// ATTACK b Q
using System;
class P { public static int /*@a*/x = 5; public static int /*@b*/Y() => 5; static void Main() { Console.WriteLine(x + new Q(1, () => 2).Get() + Y()); } }
class Q(int x, Func<int> Y) { public int Get() => x + Y(); }
