// ATTACK a -
using System;
object o = 5;
/*@a*/if (Q.A() && o is int t) Console.WriteLine(t);
F();
void F() { t = 4; Console.WriteLine(t); }
static class Q { public static bool A() => true; }
