// ATTACK a Main
using System;
class P { static void Main() { Console.WriteLine(1); Q.G(1); } } class Q { public static void /*@a*/G(int s) => Console.WriteLine(s); }
