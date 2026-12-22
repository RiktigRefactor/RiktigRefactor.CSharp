// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
using System.Threading;
class P
{
    [field: ThreadStatic] public static int /*@a*/A { get; set; }
    [field: ThreadStatic] public static event Action? /*@b*/E;
    [ThreadStatic] static int back;
    public static int /*@c*/C { get => back; set => back = value; }
    public static void AddE(Action a) { E += a; }
}
class Q { }
class Prog
{
    static void Main()
    {
        P.A = 5; P.C = 6; P.E += () => { };
        int oa = 0, oc = 0;
        var t = new Thread(() => { oa = P.A; oc = P.C; P.E += () => { }; });
        t.Start(); t.Join();
        Console.WriteLine($"{oa} {oc} {P.A} {P.C}");
    }
}
