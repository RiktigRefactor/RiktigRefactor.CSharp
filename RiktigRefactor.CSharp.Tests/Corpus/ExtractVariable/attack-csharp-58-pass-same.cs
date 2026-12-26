// ATTACK plainspin v --all
// ATTACK constpick v --all
// ATTACK constenum v --all
// ATTACK constuint v --all
// ATTACK constbyte v --all
// ATTACK formattable v --all
// ATTACK generic v --all
// ATTACK cond v --all
// ATTACK refarg v --all
// ATTACK refarg2 v --all
// ATTACK structelem v --all
// ATTACK structmove v --all
// ATTACK structlocal v --all
// ATTACK shadow v --all
// ATTACK lambdause v --all
// ATTACK lambdawrite v --all
// ATTACK staticlambda v --all
// ATTACK nameofx v --all
// ATTACK casex v --all
// ATTACK pattern v --all
// ATTACK checkedctx v --all
// ATTACK nullable v --all
// ATTACK literalforms v --all
// ATTACK zero v --all
// ATTACK thisq v --all
// ATTACK interned v --all
// ATTACK boxed v --all
// ATTACK trivia v --all
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    struct Pt { public int X; public void Move() => X++; }
    class Box { public int Total = 1; public Pt P; public Pt[] Pts = new Pt[2]; public int[] Items = { 1, 2 }; }
    static string Pick(short s) => "short";
    static string Pick(long l) => "long";
    static string Kind(object o) => "object";
    static string Kind(DayOfWeek d) => "enum";
    static string Fmt(FormattableString f) => "formattable " + f.Format;
    static string Fmt(string s) => "string " + s;
    static string Gen<T>(T a, T b) => typeof(T).Name;
    static void Bump(ref int v) => v += 10;
    static void Reset() { }
    static void plainspin()
    {
        var flag = new bool[1];
        var t = new Thread(() => { Thread.Sleep(50); flag[0] = true; });
        t.Start();
        var n = 0L;
        var first = /*[plainspin*/flag[0/*]plainspin*/];
        while (!flag[0]) { n++; if (n > 3_000_000_000L) break; }
        t.Join();
        L(first + " " + (n > 3_000_000_000L));
    }
    static void constpick()
    {
        var a = Pick(/*[constpick*/2 + 3/*]constpick*/);
        var b = Pick(2 + 3);
        L(a + b);
    }
    static void constenum()
    {
        var a = Kind(/*[constenum*/1 - 1/*]constenum*/);
        var b = Kind(1 - 1);
        L(a + b);
    }
    static void constuint()
    {
        uint u = 0;
        var a = u - /*[constuint*/2 + 3/*]constuint*/;
        var b = u - (2 + 3);
        L(a + " " + b + a.GetType().Name);
    }
    static void constbyte()
    {
        byte a = /*[constbyte*/2 + 3/*]constbyte*/;
        long b = 2 + 3;
        L(a + b);
    }
    static void formattable()
    {
        var x = 5;
        var a = Fmt(/*[formattable*/$"{x} items"/*]formattable*/);
        string b = $"{x} items";
        L(a + b);
    }
    static void generic()
    {
        long big = 1;
        var a = Gen(/*[generic*/2 + 3/*]generic*/, big);
        var b = Gen(2 + 3, 1);
        L(a + b);
    }
    static void cond()
    {
        int k = 2;
        int? a = k > 1 ? /*[cond*/k + 1/*]cond*/ : null;
        long b = k + 1;
        L(a + " " + b);
    }
    static void refarg()
    {
        var box = new Box();
        var a = /*[refarg*/box.Items[0/*]refarg*/];
        Bump(ref box.Items[0]);
        L(a + " " + box.Items[0]);
    }
    static void refarg2()
    {
        var k = 1;
        var arr = new[] { 1, 2 };
        var a = /*[refarg2*/arr[k/*]refarg2*/];
        ref int r = ref arr[k];
        r = 50;
        L(a + " " + arr[k]);
    }
    static void structelem()
    {
        var box = new Box();
        var a = /*[structelem*/box.Pts[0/*]structelem*/];
        box.Pts[0].X = 5;
        var b = box.Pts[0];
        L(a.X + " " + b.X + box.Pts[0].X);
    }
    static void structmove()
    {
        var box = new Box();
        var a = /*[structmove*/box.P/*]structmove*/.X;
        box.P.Move();
        L(a + " " + box.P.X);
    }
    static void structlocal()
    {
        var p = new Pt();
        var q = /*[structlocal*/p/*]structlocal*/;
        p.Move();
        var r = p;
        L(q.X + " " + r.X);
    }
    static void shadow()
    {
        var k = 1;
        var a = /*[shadow*/k * 2/*]shadow*/;
        Func<int, int> f = k => k * 2;
        var b = k * 2;
        L(a + b + f(10));
    }
    static void lambdause()
    {
        var k = 1;
        var a = /*[lambdause*/k * 2/*]lambdause*/;
        Func<int> f = () => k * 2;
        L(a + f());
    }
    static void lambdawrite()
    {
        var k = 1;
        var a = /*[lambdawrite*/k * 2/*]lambdawrite*/;
        Func<int> f = () => k * 2;
        k = 10;
        L(a + f());
    }
    static void staticlambda()
    {
        var a = /*[staticlambda*/2 * 3/*]staticlambda*/;
        Func<int> f = static () => 2 * 3;
        L(a + f());
    }
    static void nameofx()
    {
        var total = 4;
        var a = /*[nameofx*/total/*]nameofx*/ + 1;
        L(a + nameof(total));
    }
    static void casex()
    {
        const int K = 2;
        var a = /*[casex*/K + 1/*]casex*/;
        switch (a) { case K + 1: L("three"); break; }
    }
    static void pattern()
    {
        var k = 3;
        var a = /*[pattern*/k + 1/*]pattern*/;
        L(a is 4 && k + 1 is > 2);
    }
    static void checkedctx()
    {
        var k = int.MaxValue;
        var a = unchecked(/*[checkedctx*/k + 1/*]checkedctx*/);
        try { var b = checked(k + 1); L(b); } catch (OverflowException) { L("overflow " + a); }
    }
    static void nullable()
    {
        string? s = null;
        var a = /*[nullable*/s?.Length/*]nullable*/;
        s = "abc";
        L(a + " " + s?.Length);
    }
    static void literalforms()
    {
        var a = /*[literalforms*/16 + 1/*]literalforms*/;
        var b = 0x10 + 1;
        var c = 16L + 1;
        var d = 1_6 + 1;
        L(a + b + c + d);
    }
    static void zero()
    {
        var a = /*[zero*/0.0 * 1/*]zero*/;
        var b = -0.0 * 1;
        L(1 / a + " " + 1 / b);
    }
    static void thisq()
    {
        L(new Q().Run());
    }
    static void interned()
    {
        var x = 5;
        var a = /*[interned*/x + "!"/*]interned*/;
        var b = x + "!";
        L(ReferenceEquals(a, b));
    }
    static void boxed()
    {
        var x = 5;
        object a = /*[boxed*/x + 1/*]boxed*/;
        object b = x + 1;
        L(ReferenceEquals(a, b));
    }
    static void trivia()
    {
        var k = 2;
        var a = /*[trivia*/k * 3/*]trivia*/;
        var b = k /* times */ * // three
            3;
        var c = (k) * ((3));
        L(a + b + c);
    }
    static void Main()
    {
        Reset(); L("== plainspin"); try { plainspin(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== constpick"); try { constpick(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== constenum"); try { constenum(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== constuint"); try { constuint(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== constbyte"); try { constbyte(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== formattable"); try { formattable(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== generic"); try { generic(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== cond"); try { cond(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== refarg"); try { refarg(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== refarg2"); try { refarg2(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== structelem"); try { structelem(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== structmove"); try { structmove(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== structlocal"); try { structlocal(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== shadow"); try { shadow(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== lambdause"); try { lambdause(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== lambdawrite"); try { lambdawrite(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== staticlambda"); try { staticlambda(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== nameofx"); try { nameofx(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== casex"); try { casex(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== pattern"); try { pattern(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== checkedctx"); try { checkedctx(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== nullable"); try { nullable(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== literalforms"); try { literalforms(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== zero"); try { zero(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== thisq"); try { thisq(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== interned"); try { interned(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== boxed"); try { boxed(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== trivia"); try { trivia(); } catch (Exception e) { L("threw " + e.GetType().Name); }
    }
}
class Q
{
    int total = 3;
    public string Run()
    {
        var a = /*[thisq*/total + 1/*]thisq*/;
        var b = this.total + 1;
        total = 10;
        var c = total + 1;
        return a + " " + b + " " + c;
    }
}
