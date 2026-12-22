// ATTACK a Q
// ATTACK b Q2
// ATTACK c Q3
// ATTACK d Q4
// ATTACK e Q5
using System;
using System.Threading;
class P { [ThreadStatic] public static int /*@a*/x = 5; public static int other = 1; }
class Q { }
class P2 { [field: ThreadStatic] public static int /*@b*/X { get; set; } = 5; public static int other = 1; }
class Q2 { }
class P3 { public static int /*@c*/y = 1; }
class Q3 { [ThreadStatic] public static int x = 5; }
class P4 { public static int /*@d*/y = 1; [ThreadStatic] public static int x = 5; }
class Q4 { }
class P5 { [ThreadStatic] public static string? /*@e*/s = "init"; public static int other = 1; }
class Q5 { }
class Prog
{
    static void Main()
    {
        Console.WriteLine(P.other + P2.other + P3.y + P4.y + P5.other);
        var t = new Thread(() => Console.WriteLine($"t: {P.x} {P2.X} {Q3.x} {P4.x} {P5.s ?? "null"}"));
        t.Start(); t.Join();
        Console.WriteLine($"main: {P.x} {P2.X} {Q3.x} {P4.x} {P5.s ?? "null"}");
    }
}
