// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    int v;
    static int s;
    static P()
    {
        /*@a*/if (s == 0)
        {
            s = 5;
        }
        else
        {
            return;
        }
        s++;
    }
    ~P()
    {
        /*@b*/if (v > 0)
        {
            v = 0;
        }
        else
        {
            return;
        }
        v--;
    }
    public int this[int i]
    {
        get
        {
            /*@c*/if (i > 0)
            {
                return v + i;
            }
            else
            {
                Func<int> f = () => i - 1;
                i = f();
            }
            return i;
        }
    }
    event Action E
    {
        add
        {
            /*@d*/if (value != null)
            {
                v++;
            }
            return;
        }
        remove { }
    }
    public static P operator +(P a, int n)
    {
        /*@e*/if (n > 0)
        {
            a.v += n;
        }
        else
        {
            throw new ArgumentException("neg");
        }
        return a;
    }
    Func<int, int> fld = n =>
    {
        /*@f*/if (n > 0)
        {
            n *= 2;
        }
        return n;
    };
    static void Main()
    {
        L(s); var p = new P(); L(p[3]); L(p[-3]); p.E += () => { }; L(p.v); p += 4; L(p.v); try { p += -1; } catch (Exception e) { L(e.Message); } L(p.fld(3)); L(p.fld(-3));
    }
}
