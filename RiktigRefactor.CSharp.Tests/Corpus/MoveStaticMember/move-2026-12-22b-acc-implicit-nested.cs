// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
// ATTACK h Q
// ATTACK i Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class O : IEnumerable
{
    void Deconstruct(out int a, out int b) { a = 1; b = 2; }
    IEnumerator<int> GetEnumerator() { yield return 1; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 100; }
    void Add(int x) => Console.WriteLine("private Add");
    TaskAwaiter<int> GetAwaiter() => Task.FromResult(1).GetAwaiter();
    O(int x) { Console.WriteLine("private ctor"); }
    public O(long x) { Console.WriteLine("public ctor"); }
    int this[int i] => 1;
    public int this[long i] => 100;
    O Select(Func<int, int> f) { Console.WriteLine("private Select"); return this; }
    int Length => 3;
    public int F(int x) => x;
    void M(int x) => Console.WriteLine("private M");
    public void M(long x) => Console.WriteLine("public M");
    public class P
    {
        public static void /*@a*/A(O o) { var (a, b) = o; Console.WriteLine(a + b); }
        public static void /*@b*/B(O o) { foreach (var x in o) Console.WriteLine(x); }
        public static void /*@c*/C() { var o = new O(1L) { 5 }; }
        public static async Task /*@d*/D(O o) { Console.WriteLine(await o); }
        public static void /*@e*/E() { var o = new O(1); }
        public static void /*@f*/F(O o) { Console.WriteLine(o[0]); }
        public static void /*@g*/G(O o) { var r = from x in o select x; }
        public static void /*@h*/H(O o) { o.M(1); }
        public static void /*@i*/I(O o) { Action<int> a = o.M; a(1); }
    }
}
static class X
{
    public static void Deconstruct(this O o, out int a, out int b) { a = 100; b = 200; }
    public static void Add(this O o, int x) => Console.WriteLine("ext Add");
    public static TaskAwaiter<int> GetAwaiter(this O o) => Task.FromResult(100).GetAwaiter();
    public static O Select(this O o, Func<int, int> f) { Console.WriteLine("ext Select"); return o; }
}
class Q { }
class Prog
{
    static void Main()
    {
        var o = new O(1L);
        O.P.A(o); O.P.B(o); O.P.C(); O.P.D(o).Wait(); O.P.E(); O.P.F(o); O.P.G(o); O.P.H(o); O.P.I(o);
    }
}
