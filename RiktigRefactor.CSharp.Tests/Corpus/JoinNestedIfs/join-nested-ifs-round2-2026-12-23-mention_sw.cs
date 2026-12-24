// ATTACK plain_plain -
// ATTACK plain_at -
// ATTACK plain_uni -
// ATTACK at_plain -
// ATTACK at_at -
// ATTACK at_uni -
// ATTACK uni_plain -
// ATTACK uni_at -
// ATTACK uni_uni -
// ATTACK lam_plain -
// ATTACK locfn_plain -
using System;
using System.Collections.Generic;
using System.Linq;


partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static int t = 100;
    void Inst() { W(t); }
    static bool G(Func<object, bool> f) => f(3);
    static bool Dec(out (int, int) r) { r = (1, 2); return true; }

    static void Main()
    {
        object o = 3; int[] arr = {1, 2}; var bx = Tuple.Create(4);

        {
            /*@plain_plain*/if (T("a"))
            {
                if ((o switch { int t => t > 0, _ => false }))
                {
                    W("body");
                }
            }
            t = 5;
            W(P.t);
        }

        {
            /*@plain_at*/if (T("a"))
            {
                if ((o switch { int @t => @t > 0, _ => false }))
                {
                    W("body");
                }
            }
            t = 5;
            W(P.t);
        }

        {
            /*@plain_uni*/if (T("a"))
            {
                if ((o switch { int \u0074 => \u0074 > 0, _ => false }))
                {
                    W("body");
                }
            }
            t = 5;
            W(P.t);
        }

        {
            /*@at_plain*/if (T("a"))
            {
                if ((o switch { int t => t > 0, _ => false }))
                {
                    W("body");
                }
            }
            @t = 5;
            W(P.t);
        }

        {
            /*@at_at*/if (T("a"))
            {
                if ((o switch { int @t => @t > 0, _ => false }))
                {
                    W("body");
                }
            }
            @t = 5;
            W(P.t);
        }

        {
            /*@at_uni*/if (T("a"))
            {
                if ((o switch { int \u0074 => \u0074 > 0, _ => false }))
                {
                    W("body");
                }
            }
            @t = 5;
            W(P.t);
        }

        {
            /*@uni_plain*/if (T("a"))
            {
                if ((o switch { int t => t > 0, _ => false }))
                {
                    W("body");
                }
            }
            \u0074 = 5;
            W(P.t);
        }

        {
            /*@uni_at*/if (T("a"))
            {
                if ((o switch { int @t => @t > 0, _ => false }))
                {
                    W("body");
                }
            }
            \u0074 = 5;
            W(P.t);
        }

        {
            /*@uni_uni*/if (T("a"))
            {
                if ((o switch { int \u0074 => \u0074 > 0, _ => false }))
                {
                    W("body");
                }
            }
            \u0074 = 5;
            W(P.t);
        }

        {
            /*@lam_plain*/if (T("a"))
            {
                if ((o switch { int t => t > 0, _ => false }))
                {
                    W("body");
                }
            }
            Action act = () => { \u0074 = 6; }; act();
            W(P.t);
        }

        {
            /*@locfn_plain*/if (T("a"))
            {
                if ((o switch { int t => t > 0, _ => false }))
                {
                    W("body");
                }
            }
            void LF() { @t = 7; } LF();
            W(P.t);
        }

    }
}
