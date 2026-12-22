// ATTACK a Q1
// ATTACK b Q2
// ATTACK c Q3
// ATTACK d Q4
// ATTACK e Q5
// ATTACK f Q6
// ATTACK g Q7
// ATTACK h Q8
using System;
using System.Threading;
class P1 { [field: ThreadStatic] public static int /*@a*/X { get; } = 5; public static int other = 1; }
class Q1 { }
class P2 { [field: ThreadStatic] public static int /*@b*/X { get => field; set => field = value; } = 5; public static int other = 1; }
class Q2 { }
class P3 { public static int /*@c*/y = 1; }
class Q3 { [field: ThreadStatic] public static int X { get; set; } = 5; }
class P4 { public static int /*@d*/y = 1; [field: ThreadStatic] public static int X { get; set; } = 5; }
class Q4 { }
class P5 { [field: ThreadStatic] public static string? /*@e*/X { get; set; } = "init"; public static int other = 1; }
class Q5 { }
class P6 { public static int /*@f*/Y { get; set; } = 1; [field: ThreadStatic] public static int X { get; set; } = 5; }
class Q6 { }
class P7 { [field: ThreadStatic] [field: NonSerialized] public static int /*@g*/X { get; set; } = 5; public static int other = 1; }
class Q7 { }
class P8 { [field: ThreadStaticAttribute()] public static bool /*@h*/X { get; set; } = true; public static int other = 1; }
struct Q8 { }
class Prog
{
    static void Main()
    {
        Console.WriteLine(P1.other + P2.other + P3.y + P4.y + P5.other + P6.Y + P7.other + P8.other);
        var t = new Thread(() => Console.WriteLine($"t: {P1.X} {P2.X} {Q3.X} {P4.X} {P5.X ?? "null"} {P6.X} {P7.X} {P8.X}"));
        t.Start(); t.Join();
        Console.WriteLine($"main: {P1.X} {P2.X} {Q3.X} {P4.X} {P5.X ?? "null"} {P6.X} {P7.X} {P8.X}");
    }
}
