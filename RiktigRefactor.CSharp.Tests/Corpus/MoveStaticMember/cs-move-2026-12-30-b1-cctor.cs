// ATTACK a Q
// ATTACK b P
using System;
class P { static void Main() { Console.WriteLine("M"); R.F(); } }
class R { static R() { Console.WriteLine("cctor R"); } public static void /*@a*/F() { } }
class Q { public static void /*@b*/G() { } }
