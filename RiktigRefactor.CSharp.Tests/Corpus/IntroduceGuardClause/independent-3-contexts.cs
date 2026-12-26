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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    readonly int x;
    int y;
    P(bool c)
    {
        /*@a*/if (c)
        {
            x = 1;
        }
        else
        {
            throw new ArgumentException("no");
        }
        y = x + 1;
    }
    int Prop
    {
        get
        {
            /*@b*/if (y > 1)
            {
                return y;
            }
            else
            {
                L("small");
            }
            return -y;
        }
        set
        {
            /*@c*/if (value > 0)
            {
                y = value;
            }
            return;
        }
    }
    static IEnumerable<int> It(bool c)
    {
        yield return 0;
        /*@d*/if (c)
        {
            yield return 1;
        }
        yield break;
    }
    static IEnumerable<int> It2(bool c)
    {
        try
        {
            /*@e*/if (c)
            {
                yield return 1;
            }
            else
            {
                yield break;
            }
            yield return 2;
        }
        finally { L("fin"); }
    }
    static async Task<int> As(bool c)
    {
        /*@f*/if (c)
        {
            await Task.Yield();
        }
        else
        {
            return await Task.FromResult(5);
        }
        return 6;
    }
    static int Lk(bool c)
    {
        var o = new object();
        lock (o)
        {
            /*@g*/if (c)
            {
                L(System.Threading.Monitor.IsEntered(o));
            }
            return System.Threading.Monitor.IsEntered(o) ? 1 : 0;
        }
    }
    static int Ck(int v)
    {
        try
        {
            checked
            {
                /*@h*/if (v > 0)
                {
                    v += int.MaxValue;
                }
                else
                {
                    return unchecked(v + int.MinValue - 1);
                }
                return v;
            }
        }
        catch (OverflowException) { return -99; }
    }
    static int Tf(int v)
    {
        try
        {
            /*@i*/if (v > 0)
            {
                throw new InvalidOperationException("pos");
            }
            else
            {
                v--;
            }
            return v;
        }
        catch (Exception e) when (e.Message == "pos") { return 42; }
        finally { L("tf-fin"); }
    }
    static int Sw(int k)
    {
        int n = 0;
        switch (k)
        {
            case 0:
                n += 1;
                /*@j*/if (n < 5)
                {
                    goto case 1;
                }
                else
                {
                    n += 100;
                }
                break;
            case 1:
                n += 10;
                goto case 0;
        }
        return n;
    }
    static void Main()
    {
        L(new P(true).y); try { new P(false); } catch (Exception e) { L(e.Message); }
        var p = new P(true); L(p.Prop); p.Prop = -3; L(p.Prop); p.y = 0; L(p.Prop);
        L(string.Join(",", It(true))); L(string.Join(",", It(false)));
        L(string.Join(",", It2(true))); L(string.Join(",", It2(false)));
        L(As(true).Result); L(As(false).Result);
        L(Lk(true)); L(Lk(false)); L(Ck(1)); L(Ck(0)); L(Ck(-5)); L(Tf(1)); L(Tf(0)); L(Sw(0)); L(Sw(1)); L(Sw(2));
    }
}
