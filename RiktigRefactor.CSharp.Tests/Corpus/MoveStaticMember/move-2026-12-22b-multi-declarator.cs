// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
using System;
using System.Threading;
class P
{
    [ThreadStatic] public static int a, /*@a*/b;
    public static volatile int v1, /*@b*/v2;
    public const int K1 = 1, /*@c*/K2 = K1 + 1, K3 = K2 + 1;
    public static readonly int r1 = 1, /*@d*/r2 = 2;
    [ThreadStatic] public static int /*@e*/t1, t2;
}
class Q { }
class Prog
{
    static void Main()
    {
        P.b = 5; P.a = 6; P.t1 = 7; P.t2 = 8; P.v2 = 3;
        int ob = 0, oa = 0, ot1 = 0, ot2 = 0;
        var t = new Thread(() => { ob = P.b; oa = P.a; ot1 = P.t1; ot2 = P.t2; });
        t.Start(); t.Join();
        Console.WriteLine($"{ob} {oa} {ot1} {ot2} {P.b} {P.a} {P.v2} {P.K2} {P.K3} {P.r2}");
    }
}
