// ATTACK switchsec v --all
// ATTACK switchsec2 v --all
// ATTACK lambdascope v --all
// ATTACK localfn v --all
// ATTACK inlambda v --all
// ATTACK embedded v --all
// ATTACK exprlambda v --all
// ATTACK forinit v --all
// ATTACK foreachcoll v --all
// ATTACK usingres v --all
// ATTACK catchblock v --all
// ATTACK ifelse v --all
// ATTACK ternary v --all
// ATTACK shortcircuit v --all
// ATTACK nullcond v --all
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    class Box { public int Total = 1; }
    static void Reset() { }
    static int F(int k) => k;
    static void switchsec()
    {
        int k = 2;
        switch (k)
        {
            case 2:
                var a = /*[switchsec*/k * 3/*]switchsec*/;
                k = 7;
                var b = k * 3;
                L(a + " " + b);
                break;
        }
    }
    static void switchsec2()
    {
        int k = 2;
        switch (k)
        {
            case 2:
                var a = /*[switchsec2*/k * 3/*]switchsec2*/;
                var b = k * 3;
                L(a + " " + b);
                break;
            default:
                L(k * 3);
                break;
        }
    }
    static void lambdascope()
    {
        int k = 2;
        var outer = k * 3;
        Func<int> f = () =>
        {
            var a = /*[lambdascope*/k * 3/*]lambdascope*/;
            return a + k * 3;
        };
        k = 5;
        L(outer + f() + k * 3);
    }
    static void localfn()
    {
        int k = 2;
        var outer = k * 3;
        int Inner()
        {
            var a = /*[localfn*/k * 3/*]localfn*/;
            return a + k * 3;
        }
        k = 5;
        L(outer + Inner());
    }
    static void inlambda()
    {
        int k = 2;
        var a = /*[inlambda*/k * 3/*]inlambda*/;
        Func<int> f = () => k * 3;
        var g = new List<Func<int>> { () => k * 3 };
        L(a + f() + g[0]());
    }
    static void embedded()
    {
        int k = 2;
        var s = 0;
        if (k > 1) s += /*[embedded*/k * 3/*]embedded*/;
        if (k > 0)
            s += k * 3;
        L(s);
    }
    static void exprlambda()
    {
        int k = 2;
        Func<int, int> f = x => /*[exprlambda*/x * 3/*]exprlambda*/ + x * 3;
        L(f(k));
    }
    static void forinit()
    {
        int k = 2;
        var s = 0;
        for (var i = /*[forinit*/k * 3/*]forinit*/; i < k * 3 + 2; i++) s += k * 3;
        L(s);
    }
    static void foreachcoll()
    {
        var box = new Box();
        var arr = new[] { 1, 2 };
        var s = 0;
        foreach (var x in arr.Take(/*[foreachcoll*/box.Total + 1/*]foreachcoll*/))
        {
            s += box.Total + 1;
        }
        L(s);
    }
    static void usingres()
    {
        int k = 2;
        using (var m = new System.IO.MemoryStream(/*[usingres*/k * 3/*]usingres*/))
        {
            L(m.Capacity + k * 3);
        }
    }
    static void catchblock()
    {
        int k = 2;
        try { throw new Exception(); }
        catch (Exception) when (/*[catchblock*/k * 3/*]catchblock*/ > 0)
        {
            L(k * 3);
        }
    }
    static void ifelse()
    {
        int k = 2;
        if (/*[ifelse*/k * 3/*]ifelse*/ > 100) L("big");
        else if (k * 3 > 5) L("mid " + k * 3);
        else L("small");
    }
    static void ternary()
    {
        int k = 2;
        var a = k > 0 ? /*[ternary*/k * 3/*]ternary*/ : k * 3 + 1;
        var b = k * 3;
        L(a + b);
    }
    static void shortcircuit()
    {
        int k = 2;
        var a = k > 5 && /*[shortcircuit*/k * 3/*]shortcircuit*/ > 0;
        var b = k * 3;
        L(a + " " + b);
    }
    static void nullcond()
    {
        string? s = null;
        var a = s?.Substring(/*[nullcond*/1 + s.Length/*]nullcond*/);
        var k = s?.Length ?? 0;
        L(a + " " + k);
    }
    static void Main()
    {
        Reset(); L("== switchsec"); try { switchsec(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== switchsec2"); try { switchsec2(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== lambdascope"); try { lambdascope(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== localfn"); try { localfn(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== inlambda"); try { inlambda(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== embedded"); try { embedded(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== exprlambda"); try { exprlambda(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== forinit"); try { forinit(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== foreachcoll"); try { foreachcoll(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== usingres"); try { usingres(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== catchblock"); try { catchblock(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== ifelse"); try { ifelse(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== ternary"); try { ternary(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== shortcircuit"); try { shortcircuit(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== nullcond"); try { nullcond(); } catch (Exception e) { L("threw " + e.GetType().Name); }
    }
}
