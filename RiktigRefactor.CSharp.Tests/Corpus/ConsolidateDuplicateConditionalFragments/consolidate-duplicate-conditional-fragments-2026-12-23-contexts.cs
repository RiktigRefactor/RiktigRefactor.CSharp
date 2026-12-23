// ATTACK a -
// ATTACK b -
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

class P
{
    static void T(object? o) => Console.WriteLine(o);

    int x;
    P(bool c)
    {
        /*@a*/if (c)
        {
            x = 1;
            T(x);
        }
        else
        {
            x = 2;
            T(x);
        }
    }
    static P()
    {
        /*@b*/if (Environment.TickCount == 0)
        {
            T("s0");
            T("static");
        }
        else
        {
            T("static");
        }
    }
    int Prop
    {
        get
        {
            /*@d*/if (x == 1)
            {
                x += 10;
                return x;
            }
            else
            {
                x += 20;
                return x;
            }
        }
        set
        {
            /*@e*/if (x == 1)
            {
                x += value;
                T(value);
            }
            else
            {
                x -= value;
                T(value);
            }
        }
    }
    int this[int i]
    {
        get
        {
            /*@f*/if (x == i)
            {
                x += 10;
                return x + i;
            }
            else
            {
                x += 20;
                return x + i;
            }
        }
    }
    public static P operator -(P p)
    {
        /*@g*/if (p.x > 0)
        {
            p.x = -p.x;
            return p;
        }
        else
        {
            p.x--;
            return p;
        }
    }
    event Action? Ev
    {
        add
        {
            /*@h*/if (value == null)
            {
                x++;
                T(x);
            }
            else
            {
                x--;
                T(x);
            }
        }
        remove { }
    }
    record R(int A)
    {
        public int V
        {
            get
            {
                /*@i*/if (field == 0)
                {
                    field = A;
                    return field;
                }
                else
                {
                    field++;
                    return field;
                }
            }
        }
    }
    interface I
    {
        static int Def(bool c)
        {
            int r = 0;
            /*@j*/if (c)
            {
                r++;
                return r;
            }
            else
            {
                r--;
                return r;
            }
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        var p = new P(c);
        T(p.Prop);
        p.Prop = 5;
        T(p[1]);
        T((-p).x);
        T(new R(c ? 1 : -1).V);
        T(I.Def(c));
        p.Ev += null;
        T("abc".Twice(c));
    }
}

static class E
{
    extension(string s)
    {
        public string Twice(bool c)
        {
            string r = s;
            /*@k*/if (c)
            {
                r += s;
                return r;
            }
            else
            {
                r += "-";
                return r;
            }
        }
    }
}