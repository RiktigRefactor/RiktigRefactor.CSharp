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
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int n;
    static int Tick(int by)
    {
        n += by;
        L("tick " + n);
        return n;
    }
    static bool Parse(string s) => int.TryParse(s, out var v) && v > 0;
    static IEnumerable<int> Seq(int count)
    {
        var list = new List<int>();
        for (var i = 0; i < count; i++) list.Add(i);
        return list;
    }
    class R : IDisposable { public R(int v) { L("open " + v); } public void Dispose() => L("close"); }
    static IEnumerable<int> It()
    {
        yield return 1;
        yield return /*@a*/Tick(1);
        L("after yield");
    }
    static async System.Threading.Tasks.Task<int> As()
    {
        var v = /*@b*/Tick(await System.Threading.Tasks.Task.FromResult(2));
        return v;
    }
    static void Main()
    {
        if (n > 100)
        {
            L("no");
        }
        else if (/*@c*/Tick(1) > 0)
        {
            L("else-if");
        }
        switch (n)
        {
            case 1:
                var s = /*@d*/Tick(1);
                L(s);
                break;
        }
        for (var i = /*@e*/Tick(1); i < 4; i++)
        {
            L("loop " + i);
        }
        foreach (var x in /*@f*/Seq(2))
        {
            L("each " + x);
        }
        using (var r = new R(/*@g*/Tick(1)))
        {
            L("in using");
        }
        lock (typeof(P))
        {
            var k = /*@h*/Tick(1);
            L(k);
        }
        foreach (var y in It()) L(y);
        L(As().Result);
        if (/*@i*/Parse("5"))
        {
            L("parsed");
        }
        int Local()
        {
            return /*@j*/Tick(1);
        }
        L(Local());
        Func<int> lam = () =>
        {
            return /*@k*/Tick(1);
        };
        L(lam() + lam());
        while (n < 100)
        {
            if (n > 50) break;
            n += /*@l*/Tick(10);
        }
        try
        {
            throw new Exception("x" + /*@m*/Tick(1));
        }
        catch (Exception e) { L(e.Message); }
    }
}
