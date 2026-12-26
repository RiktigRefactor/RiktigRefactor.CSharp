// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MyInt = System.Int32;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int Neg(int x) => -x;
    static bool Pick(bool c, bool d) => c ? d : !d;
    static int Cnd(bool c) => c ? 1 : 2;
    static object? AsObj(string s) => s as object;
    static bool IsPos(int x) => x is > 0;
    static Range Rng(int a, int b) => a..b;
    static int Sw(int x) => x switch { 1 => 10, _ => 20 };
    static string? Nul(string? s) => s;
    static bool Lt(int a, int b) => a < b;
    static bool Gt(int a, int b) => a > b;
    static int New(int a) => new int[a].Length;
    static bool Show(bool x, bool y) { L(x + " " + y); return x; }
    static int Lam(int x) => new[] { x }.Select(v => v + 1).First();
    static Task<int> Tsk(int x) => Task.FromResult(x);
    static async Task Go()
    {
        int p = 5, q = 3;
        var a = (MyInt)/*@a*/Neg(p);
        L(a);
        var b = /*@b*/Pick(true, false) ? "t" : "f";
        L(b);
        var c = true ? /*@c*/Cnd(false) : 0;
        L(c);
        var d = /*@d*/AsObj("s")?.ToString();
        L(d);
        var e = !/*@e*/IsPos(p);
        L(e);
        var f = /*@f*/Rng(1, 2).End;
        L(f);
        var g = /*@g*/Sw(1) + 1;
        L(g);
        var h = /*@h*/Nul("s")!.Length;
        L(h);
        var i = Show(/*@i*/Lt(p, q), /*@j*/Gt(q, (p)));
        L(i);
        var k = $"{/*@k*/Cnd(true):D3}";
        L(k);
        var l = /*@l*/New(3) * 2;
        L(l);
        var m = /*@m*/Lam(q) - 1;
        L(m);
        var n = await /*@n*/Tsk(q) + 1;
        L(n);
    }
    static void Main() => Go().Wait();
}
