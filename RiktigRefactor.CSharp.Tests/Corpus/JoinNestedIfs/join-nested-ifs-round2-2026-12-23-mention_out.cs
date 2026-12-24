// ATTACK plain_plain -
// ATTACK plain_at -
// ATTACK plain_uni -
// ATTACK at_plain -
// ATTACK at_at -
// ATTACK at_uni -
// ATTACK uni_plain -
// ATTACK uni_at -
// ATTACK uni_uni -
// ATTACK uni8_plain -
// ATTACK uni8_at -
// ATTACK uni8_uni -
// ATTACK incr_plain -
// ATTACK incr_at -
// ATTACK incr_uni -
// ATTACK nameof_plain -
// ATTACK nameof_at -
// ATTACK nameof_uni -
// ATTACK lam_plain -
// ATTACK lam_at -
// ATTACK lam_uni -
// ATTACK locfn_plain -
// ATTACK locfn_at -
// ATTACK locfn_uni -
// ATTACK outarg_plain -
// ATTACK outarg_at -
// ATTACK outarg_uni -
// ATTACK decon_plain -
// ATTACK decon_at -
// ATTACK decon_uni -
// ATTACK interp_plain -
// ATTACK interp_at -
// ATTACK interp_uni -
// ATTACK refarg_plain -
// ATTACK refarg_at -
// ATTACK refarg_uni -
// ATTACK nested_plain -
// ATTACK nested_at -
// ATTACK nested_uni -
// ATTACK for_plain -
// ATTACK for_at -
// ATTACK for_uni -
// ATTACK foreachd_plain -
// ATTACK foreachd_at -
// ATTACK foreachd_uni -
// ATTACK this_plain -
// ATTACK this_at -
// ATTACK this_uni -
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
                if (int.TryParse("7", out var t))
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
                if (int.TryParse("7", out var @t))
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
                if (int.TryParse("7", out var \u0074))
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
                if (int.TryParse("7", out var t))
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
                if (int.TryParse("7", out var @t))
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
                if (int.TryParse("7", out var \u0074))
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
                if (int.TryParse("7", out var t))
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
                if (int.TryParse("7", out var @t))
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
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            \u0074 = 5;
            W(P.t);
        }

        {
            /*@uni8_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            \U00000074 = 5;
            W(P.t);
        }

        {
            /*@uni8_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            \U00000074 = 5;
            W(P.t);
        }

        {
            /*@uni8_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            \U00000074 = 5;
            W(P.t);
        }

        {
            /*@incr_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            @t++;
            W(P.t);
        }

        {
            /*@incr_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            @t++;
            W(P.t);
        }

        {
            /*@incr_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            @t++;
            W(P.t);
        }

        {
            /*@nameof_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            W(nameof(@t));
            W(P.t);
        }

        {
            /*@nameof_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            W(nameof(@t));
            W(P.t);
        }

        {
            /*@nameof_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            W(nameof(@t));
            W(P.t);
        }

        {
            /*@lam_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            Action act = () => { \u0074 = 6; }; act();
            W(P.t);
        }

        {
            /*@lam_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            Action act = () => { \u0074 = 6; }; act();
            W(P.t);
        }

        {
            /*@lam_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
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
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            void LF() { @t = 7; } LF();
            W(P.t);
        }

        {
            /*@locfn_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            void LF() { @t = 7; } LF();
            W(P.t);
        }

        {
            /*@locfn_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            void LF() { @t = 7; } LF();
            W(P.t);
        }

        {
            /*@outarg_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            int.TryParse("9", out \u0074);
            W(P.t);
        }

        {
            /*@outarg_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            int.TryParse("9", out \u0074);
            W(P.t);
        }

        {
            /*@outarg_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            int.TryParse("9", out \u0074);
            W(P.t);
        }

        {
            /*@decon_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            (\u0074, _) = (8, 8);
            W(P.t);
        }

        {
            /*@decon_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            (\u0074, _) = (8, 8);
            W(P.t);
        }

        {
            /*@decon_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            (\u0074, _) = (8, 8);
            W(P.t);
        }

        {
            /*@interp_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            W($"{\u0074 = 9}");
            W(P.t);
        }

        {
            /*@interp_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            W($"{\u0074 = 9}");
            W(P.t);
        }

        {
            /*@interp_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            W($"{\u0074 = 9}");
            W(P.t);
        }

        {
            /*@refarg_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            System.Threading.Interlocked.Increment(ref @t);
            W(P.t);
        }

        {
            /*@refarg_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            System.Threading.Interlocked.Increment(ref @t);
            W(P.t);
        }

        {
            /*@refarg_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            System.Threading.Interlocked.Increment(ref @t);
            W(P.t);
        }

        {
            /*@nested_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            { { @t = 11; } }
            W(P.t);
        }

        {
            /*@nested_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            { { @t = 11; } }
            W(P.t);
        }

        {
            /*@nested_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            { { @t = 11; } }
            W(P.t);
        }

        {
            /*@for_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            for (\u0074 = 0; \u0074 < 2; \u0074++) { }
            W(P.t);
        }

        {
            /*@for_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            for (\u0074 = 0; \u0074 < 2; \u0074++) { }
            W(P.t);
        }

        {
            /*@for_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            for (\u0074 = 0; \u0074 < 2; \u0074++) { }
            W(P.t);
        }

        {
            /*@foreachd_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            foreach (var q in new[]{1}) { @t += q; }
            W(P.t);
        }

        {
            /*@foreachd_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            foreach (var q in new[]{1}) { @t += q; }
            W(P.t);
        }

        {
            /*@foreachd_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            foreach (var q in new[]{1}) { @t += q; }
            W(P.t);
        }

        {
            /*@this_plain*/if (T("a"))
            {
                if (int.TryParse("7", out var t))
                {
                    W("body");
                }
            }
            new P().Inst();
            W(P.t);
        }

        {
            /*@this_at*/if (T("a"))
            {
                if (int.TryParse("7", out var @t))
                {
                    W("body");
                }
            }
            new P().Inst();
            W(P.t);
        }

        {
            /*@this_uni*/if (T("a"))
            {
                if (int.TryParse("7", out var \u0074))
                {
                    W("body");
                }
            }
            new P().Inst();
            W(P.t);
        }

    }
}
