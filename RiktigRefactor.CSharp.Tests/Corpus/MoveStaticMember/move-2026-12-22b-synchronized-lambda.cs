// ATTACK a Q
// ATTACK c Q
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
class P
{
    public static ManualResetEventSlim Gate = new(false), Entered = new(false);
    public static void Hold() { Action a = [MethodImpl(MethodImplOptions.Synchronized)] () => { Entered.Set(); Gate.Wait(); }; a(); }
    public static int /*@a*/M() { Func<int> f = [MethodImpl(MethodImplOptions.Synchronized)] () => 1; return f(); }
    public static int /*@b*/M2() { Func<int> f = [MethodImpl(MethodImplOptions.Synchronized)] () => 1; return f(); }
    public static int /*@c*/M3() => new[] { 1 }.Select([MethodImpl(MethodImplOptions.Synchronized)] (x) => x).Sum();
}
class Q { }
class Prog
{
    static void Main()
    {
        var t1 = new Thread(P.Hold); t1.Start(); P.Entered.Wait();
        bool[] done = new bool[3];
        var ts = new[] { new Thread(() => P.M()), new Thread(() => P.M2()), new Thread(() => P.M3()) };
        for (int i = 0; i < 3; i++) { ts[i].Start(); done[i] = ts[i].Join(250); }
        P.Gate.Set(); t1.Join(); foreach (var t in ts) t.Join();
        Console.WriteLine(string.Join(" ", done.Select(d => d ? "ran" : "blocked")));
    }
}
