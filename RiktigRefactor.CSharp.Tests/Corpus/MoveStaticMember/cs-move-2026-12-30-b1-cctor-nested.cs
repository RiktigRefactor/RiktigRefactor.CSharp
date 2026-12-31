// ATTACK a Q
using System;
class P { static void Main() { Console.WriteLine("M"); R.F(); } }
class R { public static void /*@a*/F() { Console.WriteLine("F"); } }
class Q : Base { }
class Base { static Base() { Console.WriteLine("base cctor"); } }
