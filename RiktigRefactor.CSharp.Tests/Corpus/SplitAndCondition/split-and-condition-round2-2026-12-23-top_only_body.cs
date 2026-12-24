// ATTACK a -
using System;
object o = 5;
/*@a*/if (Q.A() && o is int t) Console.WriteLine(t);
Console.WriteLine("end");
static class Q { public static int t = 7; public static bool A() => true; }
