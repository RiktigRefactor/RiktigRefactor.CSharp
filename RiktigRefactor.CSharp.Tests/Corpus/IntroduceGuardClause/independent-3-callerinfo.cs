// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static void Log(string m, [CallerLineNumber] int line = 0) => L(m + "@" + (line > 0));
    static int Line([CallerLineNumber] int line = 0) => line;
    static void Run(Action a, [CallerArgumentExpression("a")] string text = "") { a(); L(text.Length); }
    static bool Chk(bool v, [CallerArgumentExpression("v")] string text = "") { L(text); return v; }
    static int n;
    static int F(bool c)
    {
        /*@a*/if (c)
        {
            L(Line());
        }
        else
        {
            return 0;
        }
        return 1;
    }
    static void G(bool c)
    {
        Run(() =>
        {
            /*@b*/if (c)
            {
                n++;
            }
            else
            {
                return;
            }
            n += 10;
        });
    }
    static int H(bool c)
    {
        /*@c*/if (Chk(c
              && n > 0))
        {
            n++;
        }
        return Line();
    }
    static int I(bool c)
    {
        /*@d*/if (c)
        {
            n++;
        }
        return Chk(c ||
            n > 5) ? 1 : 2;
    }
    static int J(bool c)
    {
        /*@e*/if (c)
        {
            return 0;
        }
        else
        {
            Chk(c ||
                n > 5);
        }
        return 1;
    }
    static void Main() { F(true); F(false); G(true); G(false); L(n); H(true); H(false); L(I(true)); L(I(false)); L(J(true)); L(J(false)); }
}
