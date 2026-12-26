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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    class R : IAsyncDisposable, IDisposable { public ValueTask DisposeAsync() { L("adispose"); return default; } public void Dispose() => L("dispose"); }
    int y;
    P(bool c)
    {
        /*@a*/if (c)
        {
            y = 1;
        }
        return;
    }
    static int Catch(bool c)
    {
        try
        {
            try { throw new InvalidOperationException("x"); }
            catch (Exception e)
            {
                /*@b*/if (c)
                {
                    L("log " + e.Message);
                }
                throw;
            }
        }
        catch (Exception e2) { L(e2.Message); return 1; }
    }
    static int Fin(bool c)
    {
        int n = 0;
        try { n++; }
        finally
        {
            for (int i = 0; i < 2; i++)
            {
                /*@c*/if (c)
                {
                    n += 10;
                }
                break;
            }
        }
        return n;
    }
    static unsafe int Uns(bool c)
    {
        int v = 3;
        unsafe
        {
            int* p = &v;
            /*@d*/if (c)
            {
                *p = 9;
            }
            return *p;
        }
    }
    static int Us(bool c)
    {
        using (var r = new R())
        {
            /*@e*/if (c)
            {
                L("in using");
            }
            return 1;
        }
    }
    static async Task<int> Au(bool c)
    {
        /*@f*/if (c)
        {
            await using var r = new R();
            L("work");
        }
        else
        {
            return 0;
        }
        L("after");
        return 1;
    }
    static int Anon(bool c)
    {
        Func<int> f = delegate
        {
            /*@g*/if (c)
            {
                L("anon");
            }
            return 4;
        };
        return f();
    }
    static int Nest(bool a, bool b)
    {
        if (a)
        {
            /*@h*/if (b)
            {
                L("b");
            }
            return 1;
        }
        else
        {
            /*@i*/if (b)
            {
                L("b2");
            }
            else
            {
                return 2;
            }
            L("tail");
        }
        return 3;
    }
    static int SwLam(int k, bool c)
    {
        Func<int> f = () =>
        {
            switch (k)
            {
                case 1:
                    /*@j*/if (c)
                    {
                        var t = k + 1;
                        L(t);
                    }
                    return 1;
                default:
                    return 0;
            }
        };
        return f();
    }
    static int LocFn(bool c)
    {
        return Inner();
        static int Zero() => 0;
        int Inner()
        {
            /*@k*/if (c)
            {
                L("inner");
            }
            throw new Exception("boom" + Zero());
        }
    }
    static void Main()
    {
        L(new P(true).y); L(Catch(true)); L(Catch(false)); L(Fin(true)); L(Fin(false)); L(Uns(true)); L(Uns(false)); L(Us(true)); L(Us(false));
        L(Au(true).Result); L(Au(false).Result); L(Anon(true)); L(Anon(false));
        foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(Nest(a, b));
        L(SwLam(1, true)); L(SwLam(1, false)); try { LocFn(true); } catch (Exception e) { L(e.Message); } try { LocFn(false); } catch (Exception e) { L(e.Message); }
    }
}
