// ATTACK a Q
using System;
class P { public static int /*@a*/x = 5; static void Main() { Console.WriteLine(x + new Z(1).Get()); } }
class Q { } class Z(int x) : Q { public int Get() => x; }
