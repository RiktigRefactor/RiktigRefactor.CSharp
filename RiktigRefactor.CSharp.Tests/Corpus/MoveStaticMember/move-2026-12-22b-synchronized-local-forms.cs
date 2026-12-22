// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
class P
{
    public static int /*@a*/A { get { [MethodImpl(MethodImplOptions.Synchronized)] int L() => 1; return L(); } }
    public static event Action? /*@b*/B { add { [MethodImpl(MethodImplOptions.Synchronized)] void L() { } L(); } remove { } }
    public static int /*@c*/C() { int Outer() { [MethodImpl(MethodImplOptions.Synchronized)] int L() => 1; return L(); } return Outer(); }
    public static int /*@d*/D() { [MethodImpl((MethodImplOptions)32)] int L() => 1; return L(); }
    public static int /*@e*/E(int k) { [MethodImpl(MethodImplOptions.Synchronized)] int L() => k; return L(); }
    public static int /*@f*/F() { Func<int> f = () => { [MethodImpl(MethodImplOptions.Synchronized)] int L() => 1; return L(); }; return f(); }
    public static IEnumerable<int> /*@g*/G() { [MethodImpl(MethodImplOptions.Synchronized)] int L() => 1; yield return L(); }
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
        Console.WriteLine(Blocked(() => { _ = P.A; }));
        Console.WriteLine(Blocked(() => P.B += null));
        Console.WriteLine(Blocked(() => P.C()));
        Console.WriteLine(Blocked(() => P.D()));
        Console.WriteLine(Blocked(() => P.E(1)));
        Console.WriteLine(Blocked(() => P.F()));
        Console.WriteLine(Blocked(() => { foreach (var x in P.G()) { } }));
    }
}
