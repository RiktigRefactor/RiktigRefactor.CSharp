// ATTACK await_o -
// ATTACK await_i -
// ATTACK await_b -
// ATTACK await_f -
// ATTACK await_g -
// ATTACK awaitcfg_o -
// ATTACK awaitcfg_i -
// ATTACK awaitcfg_b -
// ATTACK awaitcfg_f -
// ATTACK awaitcfg_g -
// ATTACK lambda_o -
// ATTACK lambda_i -
// ATTACK lambda_b -
// ATTACK lambda_f -
// ATTACK lambda_g -
// ATTACK lambdablock_o -
// ATTACK lambdablock_i -
// ATTACK lambdablock_b -
// ATTACK lambdablock_f -
// ATTACK lambdablock_g -
// ATTACK bitand_o -
// ATTACK bitand_i -
// ATTACK bitand_b -
// ATTACK bitand_f -
// ATTACK bitand_g -
// ATTACK bitor_o -
// ATTACK bitor_i -
// ATTACK bitor_b -
// ATTACK bitor_f -
// ATTACK bitor_g -
// ATTACK xor_o -
// ATTACK xor_i -
// ATTACK xor_b -
// ATTACK xor_f -
// ATTACK xor_g -
// ATTACK eq_o -
// ATTACK eq_i -
// ATTACK eq_b -
// ATTACK eq_f -
// ATTACK eq_g -
// ATTACK neq_o -
// ATTACK neq_i -
// ATTACK neq_b -
// ATTACK neq_f -
// ATTACK neq_g -
// ATTACK not_o -
// ATTACK not_i -
// ATTACK not_b -
// ATTACK not_f -
// ATTACK not_g -
// ATTACK paren_o -
// ATTACK paren_i -
// ATTACK paren_b -
// ATTACK paren_f -
// ATTACK paren_g -
// ATTACK parenor_o -
// ATTACK parenor_i -
// ATTACK parenor_b -
// ATTACK parenor_f -
// ATTACK parenor_g -
// ATTACK and_o -
// ATTACK and_i -
// ATTACK and_b -
// ATTACK and_f -
// ATTACK and_g -
// ATTACK and3_o -
// ATTACK and3_i -
// ATTACK and3_b -
// ATTACK and3_f -
// ATTACK and3_g -
// ATTACK andparen_o -
// ATTACK andparen_i -
// ATTACK andparen_b -
// ATTACK andparen_f -
// ATTACK andparen_g -
// ATTACK andright_o -
// ATTACK andright_i -
// ATTACK andright_b -
// ATTACK andright_f -
// ATTACK andright_g -
// ATTACK isnullable_o -
// ATTACK isnullable_i -
// ATTACK isnullable_b -
// ATTACK isnullable_f -
// ATTACK isnullable_g -
// ATTACK astype_o -
// ATTACK astype_i -
// ATTACK astype_b -
// ATTACK astype_f -
// ATTACK astype_g -
// ATTACK istype_o -
// ATTACK istype_i -
// ATTACK istype_b -
// ATTACK istype_f -
// ATTACK istype_g -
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
            W("-- await");
            fa = true; fb = false; nb = null;
            {
            /*@await_o*/if (await AT("aw"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@await_i*/if (T("out"))
            {
                if (await AT("aw"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@await_b*/if (await AT("aw"))
                if (await AT("aw"))
                    W("body b");
            }
            {
            /*@await_f*/if (F("out"))
            {
                if (await AT("aw"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@await_g*/if (await AT("aw"))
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
            W("-- awaitcfg");
            fa = true; fb = false; nb = null;
            {
            /*@awaitcfg_o*/if (await AT("aw").ConfigureAwait(false))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@awaitcfg_i*/if (T("out"))
            {
                if (await AT("aw").ConfigureAwait(false))
                {
                    W("body i");
                }
            }
            }
            {
            /*@awaitcfg_b*/if (await AT("aw").ConfigureAwait(false))
                if (await AT("aw").ConfigureAwait(false))
                    W("body b");
            }
            {
            /*@awaitcfg_f*/if (F("out"))
            {
                if (await AT("aw").ConfigureAwait(false))
                {
                    W("body f");
                }
            }
            }
            {
            /*@awaitcfg_g*/if (await AT("aw").ConfigureAwait(false))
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
            W("-- lambda");
            fa = true; fb = false; nb = null;
            {
            /*@lambda_o*/if (((Func<bool>)(() => T("lam")))())
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@lambda_i*/if (T("out"))
            {
                if (((Func<bool>)(() => T("lam")))())
                {
                    W("body i");
                }
            }
            }
            {
            /*@lambda_b*/if (((Func<bool>)(() => T("lam")))())
                if (((Func<bool>)(() => T("lam")))())
                    W("body b");
            }
            {
            /*@lambda_f*/if (F("out"))
            {
                if (((Func<bool>)(() => T("lam")))())
                {
                    W("body f");
                }
            }
            }
            {
            /*@lambda_g*/if (((Func<bool>)(() => T("lam")))())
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
            W("-- lambdablock");
            fa = true; fb = false; nb = null;
            {
            /*@lambdablock_o*/if (new Func<bool>(() => { return T("lam2"); })())
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@lambdablock_i*/if (T("out"))
            {
                if (new Func<bool>(() => { return T("lam2"); })())
                {
                    W("body i");
                }
            }
            }
            {
            /*@lambdablock_b*/if (new Func<bool>(() => { return T("lam2"); })())
                if (new Func<bool>(() => { return T("lam2"); })())
                    W("body b");
            }
            {
            /*@lambdablock_f*/if (F("out"))
            {
                if (new Func<bool>(() => { return T("lam2"); })())
                {
                    W("body f");
                }
            }
            }
            {
            /*@lambdablock_g*/if (new Func<bool>(() => { return T("lam2"); })())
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
            W("-- bitand");
            fa = true; fb = false; nb = null;
            {
            /*@bitand_o*/if (T("b1") & T("b2"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@bitand_i*/if (T("out"))
            {
                if (T("b1") & T("b2"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@bitand_b*/if (T("b1") & T("b2"))
                if (T("b1") & T("b2"))
                    W("body b");
            }
            {
            /*@bitand_f*/if (F("out"))
            {
                if (T("b1") & T("b2"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@bitand_g*/if (T("b1") & T("b2"))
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
            W("-- bitor");
            fa = true; fb = false; nb = null;
            {
            /*@bitor_o*/if (F("b1") | T("b2"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@bitor_i*/if (T("out"))
            {
                if (F("b1") | T("b2"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@bitor_b*/if (F("b1") | T("b2"))
                if (F("b1") | T("b2"))
                    W("body b");
            }
            {
            /*@bitor_f*/if (F("out"))
            {
                if (F("b1") | T("b2"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@bitor_g*/if (F("b1") | T("b2"))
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
            W("-- xor");
            fa = true; fb = false; nb = null;
            {
            /*@xor_o*/if (F("x1") ^ T("x2"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@xor_i*/if (T("out"))
            {
                if (F("x1") ^ T("x2"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@xor_b*/if (F("x1") ^ T("x2"))
                if (F("x1") ^ T("x2"))
                    W("body b");
            }
            {
            /*@xor_f*/if (F("out"))
            {
                if (F("x1") ^ T("x2"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@xor_g*/if (F("x1") ^ T("x2"))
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
            W("-- eq");
            fa = true; fb = false; nb = null;
            {
            /*@eq_o*/if (T("e1") == T("e2"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@eq_i*/if (T("out"))
            {
                if (T("e1") == T("e2"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@eq_b*/if (T("e1") == T("e2"))
                if (T("e1") == T("e2"))
                    W("body b");
            }
            {
            /*@eq_f*/if (F("out"))
            {
                if (T("e1") == T("e2"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@eq_g*/if (T("e1") == T("e2"))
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
            W("-- neq");
            fa = true; fb = false; nb = null;
            {
            /*@neq_o*/if (T("e1") != F("e2"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@neq_i*/if (T("out"))
            {
                if (T("e1") != F("e2"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@neq_b*/if (T("e1") != F("e2"))
                if (T("e1") != F("e2"))
                    W("body b");
            }
            {
            /*@neq_f*/if (F("out"))
            {
                if (T("e1") != F("e2"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@neq_g*/if (T("e1") != F("e2"))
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
            W("-- not");
            fa = true; fb = false; nb = null;
            {
            /*@not_o*/if (!F("n"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@not_i*/if (T("out"))
            {
                if (!F("n"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@not_b*/if (!F("n"))
                if (!F("n"))
                    W("body b");
            }
            {
            /*@not_f*/if (F("out"))
            {
                if (!F("n"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@not_g*/if (!F("n"))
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
            W("-- paren");
            fa = true; fb = false; nb = null;
            {
            /*@paren_o*/if ((T("p")))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@paren_i*/if (T("out"))
            {
                if ((T("p")))
                {
                    W("body i");
                }
            }
            }
            {
            /*@paren_b*/if ((T("p")))
                if ((T("p")))
                    W("body b");
            }
            {
            /*@paren_f*/if (F("out"))
            {
                if ((T("p")))
                {
                    W("body f");
                }
            }
            }
            {
            /*@paren_g*/if ((T("p")))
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
            W("-- parenor");
            fa = true; fb = false; nb = null;
            {
            /*@parenor_o*/if ((F("p1") || T("p2")))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@parenor_i*/if (T("out"))
            {
                if ((F("p1") || T("p2")))
                {
                    W("body i");
                }
            }
            }
            {
            /*@parenor_b*/if ((F("p1") || T("p2")))
                if ((F("p1") || T("p2")))
                    W("body b");
            }
            {
            /*@parenor_f*/if (F("out"))
            {
                if ((F("p1") || T("p2")))
                {
                    W("body f");
                }
            }
            }
            {
            /*@parenor_g*/if ((F("p1") || T("p2")))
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
            W("-- and");
            fa = true; fb = false; nb = null;
            {
            /*@and_o*/if (T("a1") && T("a2"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@and_i*/if (T("out"))
            {
                if (T("a1") && T("a2"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@and_b*/if (T("a1") && T("a2"))
                if (T("a1") && T("a2"))
                    W("body b");
            }
            {
            /*@and_f*/if (F("out"))
            {
                if (T("a1") && T("a2"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@and_g*/if (T("a1") && T("a2"))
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
            W("-- and3");
            fa = true; fb = false; nb = null;
            {
            /*@and3_o*/if (T("a1") && T("a2") && T("a3"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@and3_i*/if (T("out"))
            {
                if (T("a1") && T("a2") && T("a3"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@and3_b*/if (T("a1") && T("a2") && T("a3"))
                if (T("a1") && T("a2") && T("a3"))
                    W("body b");
            }
            {
            /*@and3_f*/if (F("out"))
            {
                if (T("a1") && T("a2") && T("a3"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@and3_g*/if (T("a1") && T("a2") && T("a3"))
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
            W("-- andparen");
            fa = true; fb = false; nb = null;
            {
            /*@andparen_o*/if ((T("a1") && T("a2")))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@andparen_i*/if (T("out"))
            {
                if ((T("a1") && T("a2")))
                {
                    W("body i");
                }
            }
            }
            {
            /*@andparen_b*/if ((T("a1") && T("a2")))
                if ((T("a1") && T("a2")))
                    W("body b");
            }
            {
            /*@andparen_f*/if (F("out"))
            {
                if ((T("a1") && T("a2")))
                {
                    W("body f");
                }
            }
            }
            {
            /*@andparen_g*/if ((T("a1") && T("a2")))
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
            W("-- andright");
            fa = true; fb = false; nb = null;
            {
            /*@andright_o*/if (T("a1") && (T("a2") && T("a3")))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@andright_i*/if (T("out"))
            {
                if (T("a1") && (T("a2") && T("a3")))
                {
                    W("body i");
                }
            }
            }
            {
            /*@andright_b*/if (T("a1") && (T("a2") && T("a3")))
                if (T("a1") && (T("a2") && T("a3")))
                    W("body b");
            }
            {
            /*@andright_f*/if (F("out"))
            {
                if (T("a1") && (T("a2") && T("a3")))
                {
                    W("body f");
                }
            }
            }
            {
            /*@andright_g*/if (T("a1") && (T("a2") && T("a3")))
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
            W("-- isnullable");
            fa = true; fb = false; nb = null;
            {
            /*@isnullable_o*/if (ob is int?)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@isnullable_i*/if (T("out"))
            {
                if (ob is int?)
                {
                    W("body i");
                }
            }
            }
            {
            /*@isnullable_b*/if (ob is int?)
                if (ob is int?)
                    W("body b");
            }
            {
            /*@isnullable_f*/if (F("out"))
            {
                if (ob is int?)
                {
                    W("body f");
                }
            }
            }
            {
            /*@isnullable_g*/if (ob is int?)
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
            W("-- astype");
            fa = true; fb = false; nb = null;
            {
            /*@astype_o*/if (ob as int? == 5)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@astype_i*/if (T("out"))
            {
                if (ob as int? == 5)
                {
                    W("body i");
                }
            }
            }
            {
            /*@astype_b*/if (ob as int? == 5)
                if (ob as int? == 5)
                    W("body b");
            }
            {
            /*@astype_f*/if (F("out"))
            {
                if (ob as int? == 5)
                {
                    W("body f");
                }
            }
            }
            {
            /*@astype_g*/if (ob as int? == 5)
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
            W("-- istype");
            fa = true; fb = false; nb = null;
            {
            /*@istype_o*/if (ob is int)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@istype_i*/if (T("out"))
            {
                if (ob is int)
                {
                    W("body i");
                }
            }
            }
            {
            /*@istype_b*/if (ob is int)
                if (ob is int)
                    W("body b");
            }
            {
            /*@istype_f*/if (F("out"))
            {
                if (ob is int)
                {
                    W("body f");
                }
            }
            }
            {
            /*@istype_g*/if (ob is int)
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
