// ATTACK a Q1
// ATTACK b Q2
// ATTACK c Q3
// ATTACK d Q4
// ATTACK e Q5
// ATTACK f Q6
using System;
static class Log { public static int Say(string s) { Console.WriteLine(s); return 1; } }
partial class P1 { public static int /*@a*/x = 1; }
class Q1 { }
class P2 { public static int /*@b*/x = 1; }
partial class Q2 { }
partial class P3 { public static int /*@c*/M() => 1; }
class Q3 { }
class P4 { public static int /*@d*/M() => 1; }
partial class Q4 { }
unsafe class P5 { public static int /*@e*/M() => 1; static unsafe P5() => Log.Say("P5 cctor"); }
class Q5 { }
record P6 { public static int /*@f*/M() => 1; }
record struct Q6 { static Q6() => Log.Say("Q6 cctor"); public static int T = 0; }
class Prog
{
    static void Main()
    {
        Console.WriteLine(P1.x); Console.WriteLine(P2.x); Console.WriteLine(P3.M()); Console.WriteLine(P4.M()); Console.WriteLine(P5.M()); Console.WriteLine(P6.M());
        Console.WriteLine("touch");
        Other.Touch();
    }
}
//// FILE Other.cs
partial class P1 { public static int hook = Log.Say("P1 init"); }
partial class Q2 { public static int hook = Log.Say("Q2 init"); }
partial class P3 { static P3() { Log.Say("P3 cctor"); } public static int t; }
partial class Q4 { static Q4() { Log.Say("Q4 cctor"); } public static int t; }
class Other { public static void Touch() { _ = P1.hook; _ = Q2.hook; _ = P3.t; _ = Q4.t; _ = Q6.T; } }
