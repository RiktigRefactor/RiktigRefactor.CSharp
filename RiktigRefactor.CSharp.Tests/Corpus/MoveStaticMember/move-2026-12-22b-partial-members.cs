// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
// ATTACK h P
using System;
using System.Runtime.InteropServices;
partial class P
{
    public static partial int /*@a*/A();
    public static partial int /*@b*/B { get; }
    static partial void /*@c*/C();
    public static extern int /*@d*/getpid();
    [DllImport("libc", EntryPoint = "getppid")] public static extern int /*@e*/Ppid();
    public static unsafe delegate*<int, int> /*@f*/Fp => &Id;
    public static int /*@g*/Id(int x) => x;
    public static void Call() { C(); }
}
partial class P
{
    public static partial int A() => 1;
    public static partial int B => 2;
}
partial class Q { }
partial class Q { public static int /*@h*/H() => 8; }
class Prog { static unsafe void Main() { P.Call(); Console.WriteLine(P.A() + P.B + (P.Ppid() > 0 ? 1 : 0) + P.Fp(3) + P.Id(4) + Q.H()); delegate*<int, int> p = &P.Id; Console.WriteLine(p(5) + (p == P.Fp ? "eq" : "ne")); } }
