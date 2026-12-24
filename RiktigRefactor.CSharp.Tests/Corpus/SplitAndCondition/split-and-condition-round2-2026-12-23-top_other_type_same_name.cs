// ATTACK a -
using System;
object o = 5;
/*@a*/if (Q.A() && o is int t) Console.WriteLine(t);
Console.WriteLine(new t().V);
static class Q { public static bool A() => true; }
class t { public int V = 3; }
