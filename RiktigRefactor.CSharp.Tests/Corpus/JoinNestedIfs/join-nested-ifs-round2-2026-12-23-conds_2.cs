// ATTACK isgeneric_o -
// ATTACK isgeneric_i -
// ATTACK isgeneric_b -
// ATTACK isgeneric_f -
// ATTACK isgeneric_g -
// ATTACK lt_o -
// ATTACK lt_i -
// ATTACK lt_b -
// ATTACK lt_f -
// ATTACK lt_g -
// ATTACK gt_o -
// ATTACK gt_i -
// ATTACK gt_b -
// ATTACK gt_f -
// ATTACK gt_g -
// ATTACK ltgeneric_o -
// ATTACK ltgeneric_i -
// ATTACK ltgeneric_b -
// ATTACK ltgeneric_f -
// ATTACK ltgeneric_g -
// ATTACK prop_o -
// ATTACK prop_i -
// ATTACK prop_b -
// ATTACK prop_f -
// ATTACK prop_g -
// ATTACK vol_o -
// ATTACK vol_i -
// ATTACK vol_b -
// ATTACK vol_f -
// ATTACK vol_g -
// ATTACK refret_o -
// ATTACK refret_i -
// ATTACK refret_b -
// ATTACK refret_f -
// ATTACK refret_g -
// ATTACK refcond_o -
// ATTACK refcond_i -
// ATTACK refcond_b -
// ATTACK refcond_f -
// ATTACK refcond_g -
// ATTACK refcond2_o -
// ATTACK refcond2_i -
// ATTACK refcond2_b -
// ATTACK refcond2_f -
// ATTACK refcond2_g -
// ATTACK enumalias_o -
// ATTACK enumalias_i -
// ATTACK enumalias_b -
// ATTACK enumalias_f -
// ATTACK enumalias_g -
// ATTACK enumis_o -
// ATTACK enumis_i -
// ATTACK enumis_b -
// ATTACK enumis_f -
// ATTACK enumis_g -
// ATTACK throwing_o -
// ATTACK throwing_i -
// ATTACK throwing_b -
// ATTACK throwing_f -
// ATTACK throwing_g -
// ATTACK checked_o -
// ATTACK checked_i -
// ATTACK checked_b -
// ATTACK checked_f -
// ATTACK checked_g -
// ATTACK tupleeq_o -
// ATTACK tupleeq_i -
// ATTACK tupleeq_b -
// ATTACK tupleeq_f -
// ATTACK tupleeq_g -
// ATTACK nullcond_o -
// ATTACK nullcond_i -
// ATTACK nullcond_b -
// ATTACK nullcond_f -
// ATTACK nullcond_g -
// ATTACK nullcond2_o -
// ATTACK nullcond2_i -
// ATTACK nullcond2_b -
// ATTACK nullcond2_f -
// ATTACK nullcond2_g -
// ATTACK index_o -
// ATTACK index_i -
// ATTACK index_b -
// ATTACK index_f -
// ATTACK index_g -
// ATTACK with_o -
// ATTACK with_i -
// ATTACK with_b -
// ATTACK with_f -
// ATTACK with_g -
// ATTACK stackalloc_o -
// ATTACK stackalloc_i -
// ATTACK stackalloc_b -
// ATTACK stackalloc_f -
// ATTACK stackalloc_g -
using System;
using System.Collections.Generic;
using System.Linq;


record RR(bool V);
class Q { public bool Select(Func<int, bool> f) { Console.WriteLine("Q.Select"); return f(1); } }
class BoxC { public bool V = true; }

partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static bool fa = true, fb = false; static bool? nb = null, nt = true; static object ob = 5; static int n = 3;
    static bool Prop { get { Console.WriteLine("Prop"); return true; } set { Console.WriteLine("set Prop"); } }
    static volatile bool vol = true;
    static bool[] arr = { true, false };
    static ref bool R(int i) { Console.WriteLine("R" + i); return ref arr[i]; }
    static async System.Threading.Tasks.Task<bool> AT(string s) { await System.Threading.Tasks.Task.Yield(); Console.WriteLine("AT:" + s); return true; }
    static bool Thrower(string s) { Console.WriteLine("throw " + s); throw new InvalidOperationException(s); }
    enum E { A = 1, B = 1, C = 2 }
    static E en = E.B;

    static bool Sp(Span<int> s) { Console.WriteLine("Sp"); return s.Length == 2; }
    static unsafe bool* Ptr() { Console.WriteLine("Ptr"); fixed (bool* p = &arr[0]) return p; }
    static Func<bool> Dg = () => T("dg");
    static BoxC? Bx = new BoxC();

    static void Main() { Run().Wait(); }
    static async System.Threading.Tasks.Task Run()
    {

        try
        {
            W("-- isgeneric");
            fa = true; fb = false; nb = null;
            {
            /*@isgeneric_o*/if (ob is List<int>)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@isgeneric_i*/if (T("out"))
            {
                if (ob is List<int>)
                {
                    W("body i");
                }
            }
            }
            {
            /*@isgeneric_b*/if (ob is List<int>)
                if (ob is List<int>)
                    W("body b");
            }
            {
            /*@isgeneric_f*/if (F("out"))
            {
                if (ob is List<int>)
                {
                    W("body f");
                }
            }
            }
            {
            /*@isgeneric_g*/if (ob is List<int>)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- lt");
            fa = true; fb = false; nb = null;
            {
            /*@lt_o*/if (n < 5)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@lt_i*/if (T("out"))
            {
                if (n < 5)
                {
                    W("body i");
                }
            }
            }
            {
            /*@lt_b*/if (n < 5)
                if (n < 5)
                    W("body b");
            }
            {
            /*@lt_f*/if (F("out"))
            {
                if (n < 5)
                {
                    W("body f");
                }
            }
            }
            {
            /*@lt_g*/if (n < 5)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- gt");
            fa = true; fb = false; nb = null;
            {
            /*@gt_o*/if (n > (1))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@gt_i*/if (T("out"))
            {
                if (n > (1))
                {
                    W("body i");
                }
            }
            }
            {
            /*@gt_b*/if (n > (1))
                if (n > (1))
                    W("body b");
            }
            {
            /*@gt_f*/if (F("out"))
            {
                if (n > (1))
                {
                    W("body f");
                }
            }
            }
            {
            /*@gt_g*/if (n > (1))
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- ltgeneric");
            fa = true; fb = false; nb = null;
            {
            /*@ltgeneric_o*/if (n < n)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@ltgeneric_i*/if (T("out"))
            {
                if (n < n)
                {
                    W("body i");
                }
            }
            }
            {
            /*@ltgeneric_b*/if (n < n)
                if (n < n)
                    W("body b");
            }
            {
            /*@ltgeneric_f*/if (F("out"))
            {
                if (n < n)
                {
                    W("body f");
                }
            }
            }
            {
            /*@ltgeneric_g*/if (n < n)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- prop");
            fa = true; fb = false; nb = null;
            {
            /*@prop_o*/if (Prop)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@prop_i*/if (T("out"))
            {
                if (Prop)
                {
                    W("body i");
                }
            }
            }
            {
            /*@prop_b*/if (Prop)
                if (Prop)
                    W("body b");
            }
            {
            /*@prop_f*/if (F("out"))
            {
                if (Prop)
                {
                    W("body f");
                }
            }
            }
            {
            /*@prop_g*/if (Prop)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- vol");
            fa = true; fb = false; nb = null;
            {
            /*@vol_o*/if (vol)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@vol_i*/if (T("out"))
            {
                if (vol)
                {
                    W("body i");
                }
            }
            }
            {
            /*@vol_b*/if (vol)
                if (vol)
                    W("body b");
            }
            {
            /*@vol_f*/if (F("out"))
            {
                if (vol)
                {
                    W("body f");
                }
            }
            }
            {
            /*@vol_g*/if (vol)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- refret");
            fa = true; fb = false; nb = null;
            {
            /*@refret_o*/if (R(0))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@refret_i*/if (T("out"))
            {
                if (R(0))
                {
                    W("body i");
                }
            }
            }
            {
            /*@refret_b*/if (R(0))
                if (R(0))
                    W("body b");
            }
            {
            /*@refret_f*/if (F("out"))
            {
                if (R(0))
                {
                    W("body f");
                }
            }
            }
            {
            /*@refret_g*/if (R(0))
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- refcond");
            fa = true; fb = false; nb = null;
            {
            /*@refcond_o*/if ((fa ? ref R(0) : ref R(1)))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@refcond_i*/if (T("out"))
            {
                if ((fa ? ref R(0) : ref R(1)))
                {
                    W("body i");
                }
            }
            }
            {
            /*@refcond_b*/if ((fa ? ref R(0) : ref R(1)))
                if ((fa ? ref R(0) : ref R(1)))
                    W("body b");
            }
            {
            /*@refcond_f*/if (F("out"))
            {
                if ((fa ? ref R(0) : ref R(1)))
                {
                    W("body f");
                }
            }
            }
            {
            /*@refcond_g*/if ((fa ? ref R(0) : ref R(1)))
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- refcond2");
            fa = true; fb = false; nb = null;
            {
            /*@refcond2_o*/if (fa ? ref R(0) : ref R(1))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@refcond2_i*/if (T("out"))
            {
                if (fa ? ref R(0) : ref R(1))
                {
                    W("body i");
                }
            }
            }
            {
            /*@refcond2_b*/if (fa ? ref R(0) : ref R(1))
                if (fa ? ref R(0) : ref R(1))
                    W("body b");
            }
            {
            /*@refcond2_f*/if (F("out"))
            {
                if (fa ? ref R(0) : ref R(1))
                {
                    W("body f");
                }
            }
            }
            {
            /*@refcond2_g*/if (fa ? ref R(0) : ref R(1))
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- enumalias");
            fa = true; fb = false; nb = null;
            {
            /*@enumalias_o*/if (en == E.A)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@enumalias_i*/if (T("out"))
            {
                if (en == E.A)
                {
                    W("body i");
                }
            }
            }
            {
            /*@enumalias_b*/if (en == E.A)
                if (en == E.A)
                    W("body b");
            }
            {
            /*@enumalias_f*/if (F("out"))
            {
                if (en == E.A)
                {
                    W("body f");
                }
            }
            }
            {
            /*@enumalias_g*/if (en == E.A)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- enumis");
            fa = true; fb = false; nb = null;
            {
            /*@enumis_o*/if (en is E.A)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@enumis_i*/if (T("out"))
            {
                if (en is E.A)
                {
                    W("body i");
                }
            }
            }
            {
            /*@enumis_b*/if (en is E.A)
                if (en is E.A)
                    W("body b");
            }
            {
            /*@enumis_f*/if (F("out"))
            {
                if (en is E.A)
                {
                    W("body f");
                }
            }
            }
            {
            /*@enumis_g*/if (en is E.A)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- throwing");
            fa = true; fb = false; nb = null;
            {
            /*@throwing_o*/if (Thrower("th"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@throwing_i*/if (T("out"))
            {
                if (Thrower("th"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@throwing_b*/if (Thrower("th"))
                if (Thrower("th"))
                    W("body b");
            }
            {
            /*@throwing_f*/if (F("out"))
            {
                if (Thrower("th"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@throwing_g*/if (Thrower("th"))
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- checked");
            fa = true; fb = false; nb = null;
            {
            /*@checked_o*/if (checked(n + 1 > 0))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@checked_i*/if (T("out"))
            {
                if (checked(n + 1 > 0))
                {
                    W("body i");
                }
            }
            }
            {
            /*@checked_b*/if (checked(n + 1 > 0))
                if (checked(n + 1 > 0))
                    W("body b");
            }
            {
            /*@checked_f*/if (F("out"))
            {
                if (checked(n + 1 > 0))
                {
                    W("body f");
                }
            }
            }
            {
            /*@checked_g*/if (checked(n + 1 > 0))
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- tupleeq");
            fa = true; fb = false; nb = null;
            {
            /*@tupleeq_o*/if ((n, fa) == (3, true))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@tupleeq_i*/if (T("out"))
            {
                if ((n, fa) == (3, true))
                {
                    W("body i");
                }
            }
            }
            {
            /*@tupleeq_b*/if ((n, fa) == (3, true))
                if ((n, fa) == (3, true))
                    W("body b");
            }
            {
            /*@tupleeq_f*/if (F("out"))
            {
                if ((n, fa) == (3, true))
                {
                    W("body f");
                }
            }
            }
            {
            /*@tupleeq_g*/if ((n, fa) == (3, true))
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- nullcond");
            fa = true; fb = false; nb = null;
            {
            /*@nullcond_o*/if (ob?.Equals(5) == true)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@nullcond_i*/if (T("out"))
            {
                if (ob?.Equals(5) == true)
                {
                    W("body i");
                }
            }
            }
            {
            /*@nullcond_b*/if (ob?.Equals(5) == true)
                if (ob?.Equals(5) == true)
                    W("body b");
            }
            {
            /*@nullcond_f*/if (F("out"))
            {
                if (ob?.Equals(5) == true)
                {
                    W("body f");
                }
            }
            }
            {
            /*@nullcond_g*/if (ob?.Equals(5) == true)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- nullcond2");
            fa = true; fb = false; nb = null;
            {
            /*@nullcond2_o*/if (ob?.Equals(5) ?? false)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@nullcond2_i*/if (T("out"))
            {
                if (ob?.Equals(5) ?? false)
                {
                    W("body i");
                }
            }
            }
            {
            /*@nullcond2_b*/if (ob?.Equals(5) ?? false)
                if (ob?.Equals(5) ?? false)
                    W("body b");
            }
            {
            /*@nullcond2_f*/if (F("out"))
            {
                if (ob?.Equals(5) ?? false)
                {
                    W("body f");
                }
            }
            }
            {
            /*@nullcond2_g*/if (ob?.Equals(5) ?? false)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- index");
            fa = true; fb = false; nb = null;
            {
            /*@index_o*/if (arr[^2])
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@index_i*/if (T("out"))
            {
                if (arr[^2])
                {
                    W("body i");
                }
            }
            }
            {
            /*@index_b*/if (arr[^2])
                if (arr[^2])
                    W("body b");
            }
            {
            /*@index_f*/if (F("out"))
            {
                if (arr[^2])
                {
                    W("body f");
                }
            }
            }
            {
            /*@index_g*/if (arr[^2])
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- with");
            fa = true; fb = false; nb = null;
            {
            /*@with_o*/if ((new RR(true) with { V = T("w") }).V)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@with_i*/if (T("out"))
            {
                if ((new RR(true) with { V = T("w") }).V)
                {
                    W("body i");
                }
            }
            }
            {
            /*@with_b*/if ((new RR(true) with { V = T("w") }).V)
                if ((new RR(true) with { V = T("w") }).V)
                    W("body b");
            }
            {
            /*@with_f*/if (F("out"))
            {
                if ((new RR(true) with { V = T("w") }).V)
                {
                    W("body f");
                }
            }
            }
            {
            /*@with_g*/if ((new RR(true) with { V = T("w") }).V)
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

        try
        {
            W("-- stackalloc");
            fa = true; fb = false; nb = null;
            {
            /*@stackalloc_o*/if (Sp(stackalloc int[2]))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@stackalloc_i*/if (T("out"))
            {
                if (Sp(stackalloc int[2]))
                {
                    W("body i");
                }
            }
            }
            {
            /*@stackalloc_b*/if (Sp(stackalloc int[2]))
                if (Sp(stackalloc int[2]))
                    W("body b");
            }
            {
            /*@stackalloc_f*/if (F("out"))
            {
                if (Sp(stackalloc int[2]))
                {
                    W("body f");
                }
            }
            }
            {
            /*@stackalloc_g*/if (Sp(stackalloc int[2]))
            {
                if (F("in"))
                {
                    W("body g");
                }
            }
            W(fa + " " + fb + " " + nb);
            }
        }
        catch (Exception ex) { W(ex.GetType().Name + ex.Message); }

    }
}
