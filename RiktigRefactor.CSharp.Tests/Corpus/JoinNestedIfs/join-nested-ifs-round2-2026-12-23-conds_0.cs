// ATTACK or_o -
// ATTACK or_i -
// ATTACK or_b -
// ATTACK or_f -
// ATTACK or_g -
// ATTACK orand_o -
// ATTACK orand_i -
// ATTACK orand_b -
// ATTACK orand_f -
// ATTACK orand_g -
// ATTACK coal_o -
// ATTACK coal_i -
// ATTACK coal_b -
// ATTACK coal_f -
// ATTACK coal_g -
// ATTACK coal2_o -
// ATTACK coal2_i -
// ATTACK coal2_b -
// ATTACK coal2_f -
// ATTACK coal2_g -
// ATTACK coalthrow_o -
// ATTACK coalthrow_i -
// ATTACK coalthrow_b -
// ATTACK coalthrow_f -
// ATTACK coalthrow_g -
// ATTACK cond_o -
// ATTACK cond_i -
// ATTACK cond_b -
// ATTACK cond_f -
// ATTACK cond_g -
// ATTACK condnest_o -
// ATTACK condnest_i -
// ATTACK condnest_b -
// ATTACK condnest_f -
// ATTACK condnest_g -
// ATTACK assign_o -
// ATTACK assign_i -
// ATTACK assign_b -
// ATTACK assign_f -
// ATTACK assign_g -
// ATTACK assignprop_o -
// ATTACK assignprop_i -
// ATTACK assignprop_b -
// ATTACK assignprop_f -
// ATTACK assignprop_g -
// ATTACK orassign_o -
// ATTACK orassign_i -
// ATTACK orassign_b -
// ATTACK orassign_f -
// ATTACK orassign_g -
// ATTACK andassign_o -
// ATTACK andassign_i -
// ATTACK andassign_b -
// ATTACK andassign_f -
// ATTACK andassign_g -
// ATTACK xorassign_o -
// ATTACK xorassign_i -
// ATTACK xorassign_b -
// ATTACK xorassign_f -
// ATTACK xorassign_g -
// ATTACK coalassign_o -
// ATTACK coalassign_i -
// ATTACK coalassign_b -
// ATTACK coalassign_f -
// ATTACK coalassign_g -
// ATTACK isor_o -
// ATTACK isor_i -
// ATTACK isor_b -
// ATTACK isor_f -
// ATTACK isor_g -
// ATTACK isnotand_o -
// ATTACK isnotand_i -
// ATTACK isnotand_b -
// ATTACK isnotand_f -
// ATTACK isnotand_g -
// ATTACK isvar_o -
// ATTACK isvar_i -
// ATTACK isvar_b -
// ATTACK isvar_f -
// ATTACK isvar_g -
// ATTACK isrel_o -
// ATTACK isrel_i -
// ATTACK isrel_b -
// ATTACK isrel_f -
// ATTACK isrel_g -
// ATTACK switch_o -
// ATTACK switch_i -
// ATTACK switch_b -
// ATTACK switch_f -
// ATTACK switch_g -
// ATTACK cast_o -
// ATTACK cast_i -
// ATTACK cast_b -
// ATTACK cast_f -
// ATTACK cast_g -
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
            W("-- or");
            fa = true; fb = false; nb = null;
            {
            /*@or_o*/if (F("o1") || T("o2"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@or_i*/if (T("out"))
            {
                if (F("o1") || T("o2"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@or_b*/if (F("o1") || T("o2"))
                if (F("o1") || T("o2"))
                    W("body b");
            }
            {
            /*@or_f*/if (F("out"))
            {
                if (F("o1") || T("o2"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@or_g*/if (F("o1") || T("o2"))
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
            W("-- orand");
            fa = true; fb = false; nb = null;
            {
            /*@orand_o*/if (F("o1") || T("o2") && T("o3"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@orand_i*/if (T("out"))
            {
                if (F("o1") || T("o2") && T("o3"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@orand_b*/if (F("o1") || T("o2") && T("o3"))
                if (F("o1") || T("o2") && T("o3"))
                    W("body b");
            }
            {
            /*@orand_f*/if (F("out"))
            {
                if (F("o1") || T("o2") && T("o3"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@orand_g*/if (F("o1") || T("o2") && T("o3"))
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
            W("-- coal");
            fa = true; fb = false; nb = null;
            {
            /*@coal_o*/if (nb ?? T("c"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@coal_i*/if (T("out"))
            {
                if (nb ?? T("c"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@coal_b*/if (nb ?? T("c"))
                if (nb ?? T("c"))
                    W("body b");
            }
            {
            /*@coal_f*/if (F("out"))
            {
                if (nb ?? T("c"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@coal_g*/if (nb ?? T("c"))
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
            W("-- coal2");
            fa = true; fb = false; nb = null;
            {
            /*@coal2_o*/if (nt ?? F("c"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@coal2_i*/if (T("out"))
            {
                if (nt ?? F("c"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@coal2_b*/if (nt ?? F("c"))
                if (nt ?? F("c"))
                    W("body b");
            }
            {
            /*@coal2_f*/if (F("out"))
            {
                if (nt ?? F("c"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@coal2_g*/if (nt ?? F("c"))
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
            W("-- coalthrow");
            fa = true; fb = false; nb = null;
            {
            /*@coalthrow_o*/if (nt ?? throw new Exception("x"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@coalthrow_i*/if (T("out"))
            {
                if (nt ?? throw new Exception("x"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@coalthrow_b*/if (nt ?? throw new Exception("x"))
                if (nt ?? throw new Exception("x"))
                    W("body b");
            }
            {
            /*@coalthrow_f*/if (F("out"))
            {
                if (nt ?? throw new Exception("x"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@coalthrow_g*/if (nt ?? throw new Exception("x"))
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
            W("-- cond");
            fa = true; fb = false; nb = null;
            {
            /*@cond_o*/if (T("q") ? T("y") : F("n"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@cond_i*/if (T("out"))
            {
                if (T("q") ? T("y") : F("n"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@cond_b*/if (T("q") ? T("y") : F("n"))
                if (T("q") ? T("y") : F("n"))
                    W("body b");
            }
            {
            /*@cond_f*/if (F("out"))
            {
                if (T("q") ? T("y") : F("n"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@cond_g*/if (T("q") ? T("y") : F("n"))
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
            W("-- condnest");
            fa = true; fb = false; nb = null;
            {
            /*@condnest_o*/if (F("q") ? T("y") : T("q2") ? T("y2") : F("n2"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@condnest_i*/if (T("out"))
            {
                if (F("q") ? T("y") : T("q2") ? T("y2") : F("n2"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@condnest_b*/if (F("q") ? T("y") : T("q2") ? T("y2") : F("n2"))
                if (F("q") ? T("y") : T("q2") ? T("y2") : F("n2"))
                    W("body b");
            }
            {
            /*@condnest_f*/if (F("out"))
            {
                if (F("q") ? T("y") : T("q2") ? T("y2") : F("n2"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@condnest_g*/if (F("q") ? T("y") : T("q2") ? T("y2") : F("n2"))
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
            W("-- assign");
            fa = true; fb = false; nb = null;
            {
            /*@assign_o*/if (fa = T("as"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@assign_i*/if (T("out"))
            {
                if (fa = T("as"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@assign_b*/if (fa = T("as"))
                if (fa = T("as"))
                    W("body b");
            }
            {
            /*@assign_f*/if (F("out"))
            {
                if (fa = T("as"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@assign_g*/if (fa = T("as"))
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
            W("-- assignprop");
            fa = true; fb = false; nb = null;
            {
            /*@assignprop_o*/if (Prop = T("as"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@assignprop_i*/if (T("out"))
            {
                if (Prop = T("as"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@assignprop_b*/if (Prop = T("as"))
                if (Prop = T("as"))
                    W("body b");
            }
            {
            /*@assignprop_f*/if (F("out"))
            {
                if (Prop = T("as"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@assignprop_g*/if (Prop = T("as"))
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
            W("-- orassign");
            fa = true; fb = false; nb = null;
            {
            /*@orassign_o*/if (fb |= T("oa"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@orassign_i*/if (T("out"))
            {
                if (fb |= T("oa"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@orassign_b*/if (fb |= T("oa"))
                if (fb |= T("oa"))
                    W("body b");
            }
            {
            /*@orassign_f*/if (F("out"))
            {
                if (fb |= T("oa"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@orassign_g*/if (fb |= T("oa"))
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
            W("-- andassign");
            fa = true; fb = false; nb = null;
            {
            /*@andassign_o*/if (fa &= T("aa"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@andassign_i*/if (T("out"))
            {
                if (fa &= T("aa"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@andassign_b*/if (fa &= T("aa"))
                if (fa &= T("aa"))
                    W("body b");
            }
            {
            /*@andassign_f*/if (F("out"))
            {
                if (fa &= T("aa"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@andassign_g*/if (fa &= T("aa"))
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
            W("-- xorassign");
            fa = true; fb = false; nb = null;
            {
            /*@xorassign_o*/if (fb ^= T("xa"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@xorassign_i*/if (T("out"))
            {
                if (fb ^= T("xa"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@xorassign_b*/if (fb ^= T("xa"))
                if (fb ^= T("xa"))
                    W("body b");
            }
            {
            /*@xorassign_f*/if (F("out"))
            {
                if (fb ^= T("xa"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@xorassign_g*/if (fb ^= T("xa"))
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
            W("-- coalassign");
            fa = true; fb = false; nb = null;
            {
            /*@coalassign_o*/if (nb ??= T("ca"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@coalassign_i*/if (T("out"))
            {
                if (nb ??= T("ca"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@coalassign_b*/if (nb ??= T("ca"))
                if (nb ??= T("ca"))
                    W("body b");
            }
            {
            /*@coalassign_f*/if (F("out"))
            {
                if (nb ??= T("ca"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@coalassign_g*/if (nb ??= T("ca"))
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
            W("-- isor");
            fa = true; fb = false; nb = null;
            {
            /*@isor_o*/if (ob is 4 or 5)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@isor_i*/if (T("out"))
            {
                if (ob is 4 or 5)
                {
                    W("body i");
                }
            }
            }
            {
            /*@isor_b*/if (ob is 4 or 5)
                if (ob is 4 or 5)
                    W("body b");
            }
            {
            /*@isor_f*/if (F("out"))
            {
                if (ob is 4 or 5)
                {
                    W("body f");
                }
            }
            }
            {
            /*@isor_g*/if (ob is 4 or 5)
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
            W("-- isnotand");
            fa = true; fb = false; nb = null;
            {
            /*@isnotand_o*/if (ob is not null and not string)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@isnotand_i*/if (T("out"))
            {
                if (ob is not null and not string)
                {
                    W("body i");
                }
            }
            }
            {
            /*@isnotand_b*/if (ob is not null and not string)
                if (ob is not null and not string)
                    W("body b");
            }
            {
            /*@isnotand_f*/if (F("out"))
            {
                if (ob is not null and not string)
                {
                    W("body f");
                }
            }
            }
            {
            /*@isnotand_g*/if (ob is not null and not string)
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
            W("-- isvar");
            fa = true; fb = false; nb = null;
            {
            /*@isvar_o*/if (ob is var zz1a && zz1a != null)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@isvar_i*/if (T("out"))
            {
                if (ob is var zz1b && zz1b != null)
                {
                    W("body i");
                }
            }
            }
            {
            /*@isvar_b*/if (ob is var zz1c && zz1c != null)
                if (ob is var zz1d && zz1d != null)
                    W("body b");
            }
            {
            /*@isvar_f*/if (F("out"))
            {
                if (ob is var zz1e && zz1e != null)
                {
                    W("body f");
                }
            }
            }
            {
            /*@isvar_g*/if (ob is var zz1f && zz1f != null)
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
            W("-- isrel");
            fa = true; fb = false; nb = null;
            {
            /*@isrel_o*/if (n is > 1 and < 9 or 100)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@isrel_i*/if (T("out"))
            {
                if (n is > 1 and < 9 or 100)
                {
                    W("body i");
                }
            }
            }
            {
            /*@isrel_b*/if (n is > 1 and < 9 or 100)
                if (n is > 1 and < 9 or 100)
                    W("body b");
            }
            {
            /*@isrel_f*/if (F("out"))
            {
                if (n is > 1 and < 9 or 100)
                {
                    W("body f");
                }
            }
            }
            {
            /*@isrel_g*/if (n is > 1 and < 9 or 100)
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
            W("-- switch");
            fa = true; fb = false; nb = null;
            {
            /*@switch_o*/if (n switch { 3 => T("s3"), _ => F("s_") })
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@switch_i*/if (T("out"))
            {
                if (n switch { 3 => T("s3"), _ => F("s_") })
                {
                    W("body i");
                }
            }
            }
            {
            /*@switch_b*/if (n switch { 3 => T("s3"), _ => F("s_") })
                if (n switch { 3 => T("s3"), _ => F("s_") })
                    W("body b");
            }
            {
            /*@switch_f*/if (F("out"))
            {
                if (n switch { 3 => T("s3"), _ => F("s_") })
                {
                    W("body f");
                }
            }
            }
            {
            /*@switch_g*/if (n switch { 3 => T("s3"), _ => F("s_") })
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
            W("-- cast");
            fa = true; fb = false; nb = null;
            {
            /*@cast_o*/if ((bool)(object)T("cast"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@cast_i*/if (T("out"))
            {
                if ((bool)(object)T("cast"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@cast_b*/if ((bool)(object)T("cast"))
                if ((bool)(object)T("cast"))
                    W("body b");
            }
            {
            /*@cast_f*/if (F("out"))
            {
                if ((bool)(object)T("cast"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@cast_g*/if ((bool)(object)T("cast"))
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
