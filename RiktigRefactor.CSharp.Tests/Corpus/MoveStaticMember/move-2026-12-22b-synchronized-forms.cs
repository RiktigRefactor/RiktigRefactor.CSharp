// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
// ATTACK h Q
// ATTACK i Q
// ATTACK j Q --allow-delegate-identity-changes
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using MI = System.Runtime.CompilerServices.MethodImplAttribute;
class P
{
    [MethodImpl(MethodImplOptions.Synchronized)] public static int /*@a*/A() => 1;
    public static int /*@b*/B { [MethodImpl(MethodImplOptions.Synchronized)] get => 1; }
    [method: MethodImpl(MethodImplOptions.Synchronized)] public static event Action? /*@c*/C;
    public static event Action? /*@d*/D { [MethodImpl(MethodImplOptions.Synchronized)] add { } remove { } }
    [MethodImpl((MethodImplOptions)32)] public static int /*@e*/E() => 1;
    [MethodImpl(32)] public static int /*@f*/F() => 1;
    [MI(MethodImplOptions.Synchronized | MethodImplOptions.NoInlining)] public static int /*@g*/G() => 1;
    public static int /*@h*/H() { [MethodImpl(MethodImplOptions.Synchronized)] static int L() => 1; return L(); }
    public static int /*@i*/I() { [MethodImpl(MethodImplOptions.Synchronized)] int L() => 1; return L(); }
    public static int /*@j*/J() { var f = [MethodImpl(MethodImplOptions.Synchronized)] () => 1; return f(); }
    const MethodImplOptions Opt = MethodImplOptions.Synchronized;
}
class Q { }
class Prog
{
    static bool Blocked(Action a)
    {
        var t = new Thread(() => a()) { IsBackground = true };
        bool done;
        lock (typeof(P)) { t.Start(); done = t.Join(250); }
        t.Join();
        return !done;
    }
    static void Main()
    {
        Console.WriteLine(Blocked(() => P.A()));
        Console.WriteLine(Blocked(() => { _ = P.B; }));
        Console.WriteLine(Blocked(() => P.C += null));
        Console.WriteLine(Blocked(() => P.D += null));
        Console.WriteLine(Blocked(() => P.E()));
        Console.WriteLine(Blocked(() => P.F()));
        Console.WriteLine(Blocked(() => P.G()));
        Console.WriteLine(Blocked(() => P.H()));
        Console.WriteLine(Blocked(() => P.I()));
        Console.WriteLine(Blocked(() => P.J()));
    }
}
