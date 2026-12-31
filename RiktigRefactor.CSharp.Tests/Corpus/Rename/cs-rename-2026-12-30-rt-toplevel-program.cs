// ATTACK a Program
using System;
Console.WriteLine("main");
Console.WriteLine(Q.V);
partial class /*@a*/Q { static Q() => Console.WriteLine("cctor"); public static int V = 1; }
