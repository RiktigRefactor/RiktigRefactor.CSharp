// ATTACK a Q
using System;
using System.Diagnostics;
class P
{
    public static void /*@a*/F() { [Conditional("DEBUGX")] static void L() => Console.WriteLine("L"); L(); Console.WriteLine("F"); }
    static void Main() { F(); }
}
class Q { }
