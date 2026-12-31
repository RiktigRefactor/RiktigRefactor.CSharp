// ATTACK a Program
// ATTACK b Mm
using System;
partial class /*@a*/Q { static Q() => Console.WriteLine("cctor"); public static int V = 1; }
class P { static void Main() { Console.WriteLine("main"); Console.WriteLine(Q.V); } }
class /*@b*/Z { }
