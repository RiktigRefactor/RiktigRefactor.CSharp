// ATTACK a Q
using System;
class O1 { [Obsolete("no", true)] public static int X() => 1; }
[Obsolete] class P { public static int /*@a*/F() => O1.X(); static void Main() => Console.WriteLine(F()); }
class Q { }
