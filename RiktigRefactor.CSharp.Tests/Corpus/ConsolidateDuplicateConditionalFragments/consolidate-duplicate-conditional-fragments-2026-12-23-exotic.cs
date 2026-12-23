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
// ATTACK l -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Va(__arglist) { var it = new ArgIterator(__arglist); T(it.GetRemainingCount()); }
    static int Id(int v) => v;
    static int Sum(ReadOnlySpan<int> s) { int t = 0; foreach (var v in s) t += v; return t; }
    record W(int A) { public int B { get; set; } }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int x = 0;
        /*@a*/if (c)
        {
            x++;
            Va(__arglist(x, "s"));
        }
        else
        {
            x--;
            Va(__arglist(x, "s"));
        }
        unsafe
        {
            delegate*<int, int> fp = &Id;
            /*@b*/if (c)
            {
                x++;
                T(fp(x));
            }
            else
            {
                x--;
                T(fp(x));
            }
            /*@d*/if (c)
            {
                x++;
                fp = &Id;
            }
            else
            {
                x--;
                fp = &Id;
            }
            T(fp(x));
            /*@e*/if (c)
            {
                x++;
                T(((delegate*<int, int>)&Id)(x));
            }
            else
            {
                x--;
                T(((delegate*<int, int>)&Id)(x));
            }
            /*@f*/if (c)
            {
                x++;
                T(Sum(stackalloc int[] { x, 2 }));
            }
            else
            {
                x--;
                T(Sum(stackalloc int[] { x, 2 }));
            }
        }
        /*@g*/if (c)
        {
            x++;
            T("é\u00e9\U0001F600".Length + "ｘ"u8.Length);
        }
        else
        {
            x--;
            T("é\u00e9\U0001F600".Length + "ｘ"u8.Length);
        }
        int @if = 1, ünï = 2;
        /*@h*/if (c)
        {
            x++;
            T(@if + ünï);
        }
        else
        {
            x--;
            T(@if + ünï);
        }
        /*@i*/if (c)
        {
            x++;
            T(x is not > 5 and not < -5 or 100);
        }
        else
        {
            x--;
            T(x is not > 5 and not < -5 or 100);
        }
        W w = new(1);
        /*@j*/if (c)
        {
            x++;
            w = w with { A = x };
        }
        else
        {
            x--;
            w = w with { A = x };
        }
        T(w);
        W? wn = c ? w : null;
        /*@k*/if (c)
        {
            x++;
            wn?.B = x;
        }
        else
        {
            x--;
            wn?.B = x;
        }
        T(wn?.B);
        /*@l*/if (c)
        {
            x++;
            T(default(TypedReference).Equals(null) is var _);
        }
        else
        {
            x--;
            T("skip");
        }
    }
}
