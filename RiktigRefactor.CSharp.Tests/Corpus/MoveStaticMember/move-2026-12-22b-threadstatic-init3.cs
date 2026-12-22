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
using TS = System.ThreadStaticAttribute;
class P1 { [TS] public static int /*@a*/X = 5; public static int other = 1; }
class Q1 { }
class P2 { [global::System.ThreadStatic] public static int /*@b*/X = 5; public static int other = 1; }
class Q2 { }
class P3 { public static int /*@c*/y = 1; }
class Q3 { [Obsolete, ThreadStatic] public static int X = 5; }
class P4 { public static int /*@d*/y = 1; [TS] public static int X = 5; }
class Q4 { }
class P5 { [field: ThreadStatic] public static event Action? /*@e*/X = null; public static int other = 1; public static bool Has => X != null; public static bool HasQ => false; }
class Q5 { }
class P6 { public static int /*@f*/Y { get => 1; } [field: ThreadStatic] public static int X { get; set; } = 5; }
class Q6 { }
class P7 { public static int /*@g*/M() => 1; [field: ThreadStatic] public static int X { get; set; } = 5; }
class Q7 { [field: ThreadStatic] public static int X { get; set; } = 5; }
class P8 { public const int /*@h*/K = 1; [field: ThreadStatic] public static int X { get; set; } = 5; }
class Q8 { [field: ThreadStatic] public static int X { get; set; } = 5; }
class Prog
{
    static void Main()
    {
        Console.WriteLine(P1.other + P2.other + P3.y + P4.y + P5.other + P6.Y + P7.M() + P8.K);
        var t = new Thread(() => Console.WriteLine($"t: {P1.X} {P2.X} {Q3.X} {P4.X} {P6.X} {P7.X} {Q7.X} {P8.X} {Q8.X}"));
        t.Start(); t.Join();
        Console.WriteLine($"main: {P1.X} {P2.X} {Q3.X} {P4.X} {P6.X} {P7.X} {Q7.X} {P8.X} {Q8.X}");
    }
}
