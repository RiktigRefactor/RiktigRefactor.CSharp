// ATTACK a Q1
// ATTACK b Q2
// ATTACK c Q3
// ATTACK d Q4
using System;
static class Log { public static Action Make(string s) { Console.WriteLine(s); return () => { }; } }
class P1 { public static int /*@a*/x = 1; public static event Action E = Log.Make("P1 init"); public static void Touch() { E?.Invoke(); } }
class Q1 { }
class P2 { public static int /*@b*/x = 1; }
class Q2 { public static event Action E = Log.Make("Q2 init"); public static void Touch() { E?.Invoke(); } }
class P3 { public static event Action /*@c*/E = Log.Make("P3 E init"); public static int other = 1; }
class Q3 { }
class P4 { public static event Action? /*@d*/E = null; public static int other = 1; static int hook = Log.Make("P4 init").GetHashCode(); }
class Q4 { }
class Prog
{
    static void Main()
    {
        Console.WriteLine(P1.x); Console.WriteLine(P2.x); Console.WriteLine(P3.other); P4.E += null; 
        Console.WriteLine("touch");
        P1.Touch(); Q2.Touch(); P3.E += null; Console.WriteLine(P4.other);
    }
}
