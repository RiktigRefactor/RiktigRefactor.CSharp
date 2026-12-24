// ATTACK query_o -
// ATTACK query_i -
// ATTACK query_b -
// ATTACK query_f -
// ATTACK query_g -
// ATTACK queryraw_o -
// ATTACK queryraw_i -
// ATTACK queryraw_b -
// ATTACK queryraw_f -
// ATTACK queryraw_g -
// ATTACK interp_o -
// ATTACK interp_i -
// ATTACK interp_b -
// ATTACK interp_f -
// ATTACK interp_g -
// ATTACK suppress_o -
// ATTACK suppress_i -
// ATTACK suppress_b -
// ATTACK suppress_f -
// ATTACK suppress_g -
// ATTACK default_o -
// ATTACK default_i -
// ATTACK default_b -
// ATTACK default_f -
// ATTACK default_g -
// ATTACK typeof_o -
// ATTACK typeof_i -
// ATTACK typeof_b -
// ATTACK typeof_f -
// ATTACK typeof_g -
// ATTACK anon_o -
// ATTACK anon_i -
// ATTACK anon_b -
// ATTACK anon_f -
// ATTACK anon_g -
// ATTACK isnull_o -
// ATTACK isnull_i -
// ATTACK isnull_b -
// ATTACK isnull_f -
// ATTACK isnull_g -
// ATTACK comment_o -
// ATTACK comment_i -
// ATTACK comment_b -
// ATTACK comment_f -
// ATTACK comment_g -
// ATTACK unary_o -
// ATTACK unary_i -
// ATTACK unary_b -
// ATTACK unary_f -
// ATTACK unary_g -
// ATTACK outvar_o -
// ATTACK outvar_i -
// ATTACK outvar_b -
// ATTACK outvar_f -
// ATTACK outvar_g -
// ATTACK pointer_o -
// ATTACK pointer_i -
// ATTACK pointer_b -
// ATTACK pointer_f -
// ATTACK pointer_g -
// ATTACK sizeof_o -
// ATTACK sizeof_i -
// ATTACK sizeof_b -
// ATTACK sizeof_f -
// ATTACK sizeof_g -
// ATTACK range_o -
// ATTACK range_i -
// ATTACK range_b -
// ATTACK range_f -
// ATTACK range_g -
// ATTACK dictinit_o -
// ATTACK dictinit_i -
// ATTACK dictinit_b -
// ATTACK dictinit_f -
// ATTACK dictinit_g -
// ATTACK coll_o -
// ATTACK coll_i -
// ATTACK coll_b -
// ATTACK coll_f -
// ATTACK coll_g -
// ATTACK delegatecall_o -
// ATTACK delegatecall_i -
// ATTACK delegatecall_b -
// ATTACK delegatecall_f -
// ATTACK delegatecall_g -
// ATTACK condaccessassign_o -
// ATTACK condaccessassign_i -
// ATTACK condaccessassign_b -
// ATTACK condaccessassign_f -
// ATTACK condaccessassign_g -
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
            W("-- query");
            fa = true; fb = false; nb = null;
            {
            /*@query_o*/if ((from z in new[] { 1 } select z).Any())
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@query_i*/if (T("out"))
            {
                if ((from z in new[] { 1 } select z).Any())
                {
                    W("body i");
                }
            }
            }
            {
            /*@query_b*/if ((from z in new[] { 1 } select z).Any())
                if ((from z in new[] { 1 } select z).Any())
                    W("body b");
            }
            {
            /*@query_f*/if (F("out"))
            {
                if ((from z in new[] { 1 } select z).Any())
                {
                    W("body f");
                }
            }
            }
            {
            /*@query_g*/if ((from z in new[] { 1 } select z).Any())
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
            W("-- queryraw");
            fa = true; fb = false; nb = null;
            {
            /*@queryraw_o*/if (from z in new Q() select T("q"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@queryraw_i*/if (T("out"))
            {
                if (from z in new Q() select T("q"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@queryraw_b*/if (from z in new Q() select T("q"))
                if (from z in new Q() select T("q"))
                    W("body b");
            }
            {
            /*@queryraw_f*/if (F("out"))
            {
                if (from z in new Q() select T("q"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@queryraw_g*/if (from z in new Q() select T("q"))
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
            W("-- interp");
            fa = true; fb = false; nb = null;
            {
            /*@interp_o*/if ($"{n}" == "3")
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@interp_i*/if (T("out"))
            {
                if ($"{n}" == "3")
                {
                    W("body i");
                }
            }
            }
            {
            /*@interp_b*/if ($"{n}" == "3")
                if ($"{n}" == "3")
                    W("body b");
            }
            {
            /*@interp_f*/if (F("out"))
            {
                if ($"{n}" == "3")
                {
                    W("body f");
                }
            }
            }
            {
            /*@interp_g*/if ($"{n}" == "3")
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
            W("-- suppress");
            fa = true; fb = false; nb = null;
            {
            /*@suppress_o*/if (T("sup")!)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@suppress_i*/if (T("out"))
            {
                if (T("sup")!)
                {
                    W("body i");
                }
            }
            }
            {
            /*@suppress_b*/if (T("sup")!)
                if (T("sup")!)
                    W("body b");
            }
            {
            /*@suppress_f*/if (F("out"))
            {
                if (T("sup")!)
                {
                    W("body f");
                }
            }
            }
            {
            /*@suppress_g*/if (T("sup")!)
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
            W("-- default");
            fa = true; fb = false; nb = null;
            {
            /*@default_o*/if (B(default, "d"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@default_i*/if (T("out"))
            {
                if (B(default, "d"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@default_b*/if (B(default, "d"))
                if (B(default, "d"))
                    W("body b");
            }
            {
            /*@default_f*/if (F("out"))
            {
                if (B(default, "d"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@default_g*/if (B(default, "d"))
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
            W("-- typeof");
            fa = true; fb = false; nb = null;
            {
            /*@typeof_o*/if (typeof(int) == ob.GetType())
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@typeof_i*/if (T("out"))
            {
                if (typeof(int) == ob.GetType())
                {
                    W("body i");
                }
            }
            }
            {
            /*@typeof_b*/if (typeof(int) == ob.GetType())
                if (typeof(int) == ob.GetType())
                    W("body b");
            }
            {
            /*@typeof_f*/if (F("out"))
            {
                if (typeof(int) == ob.GetType())
                {
                    W("body f");
                }
            }
            }
            {
            /*@typeof_g*/if (typeof(int) == ob.GetType())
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
            W("-- anon");
            fa = true; fb = false; nb = null;
            {
            /*@anon_o*/if (new { V = T("anon") }.V)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@anon_i*/if (T("out"))
            {
                if (new { V = T("anon") }.V)
                {
                    W("body i");
                }
            }
            }
            {
            /*@anon_b*/if (new { V = T("anon") }.V)
                if (new { V = T("anon") }.V)
                    W("body b");
            }
            {
            /*@anon_f*/if (F("out"))
            {
                if (new { V = T("anon") }.V)
                {
                    W("body f");
                }
            }
            }
            {
            /*@anon_g*/if (new { V = T("anon") }.V)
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
            W("-- isnull");
            fa = true; fb = false; nb = null;
            {
            /*@isnull_o*/if (ob is null)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@isnull_i*/if (T("out"))
            {
                if (ob is null)
                {
                    W("body i");
                }
            }
            }
            {
            /*@isnull_b*/if (ob is null)
                if (ob is null)
                    W("body b");
            }
            {
            /*@isnull_f*/if (F("out"))
            {
                if (ob is null)
                {
                    W("body f");
                }
            }
            }
            {
            /*@isnull_g*/if (ob is null)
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
            W("-- comment");
            fa = true; fb = false; nb = null;
            {
            /*@comment_o*/if (T("c1") /* || */)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@comment_i*/if (T("out"))
            {
                if (T("c1") /* || */)
                {
                    W("body i");
                }
            }
            }
            {
            /*@comment_b*/if (T("c1") /* || */)
                if (T("c1") /* || */)
                    W("body b");
            }
            {
            /*@comment_f*/if (F("out"))
            {
                if (T("c1") /* || */)
                {
                    W("body f");
                }
            }
            }
            {
            /*@comment_g*/if (T("c1") /* || */)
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
            W("-- unary");
            fa = true; fb = false; nb = null;
            {
            /*@unary_o*/if (!!T("u"))
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@unary_i*/if (T("out"))
            {
                if (!!T("u"))
                {
                    W("body i");
                }
            }
            }
            {
            /*@unary_b*/if (!!T("u"))
                if (!!T("u"))
                    W("body b");
            }
            {
            /*@unary_f*/if (F("out"))
            {
                if (!!T("u"))
                {
                    W("body f");
                }
            }
            }
            {
            /*@unary_g*/if (!!T("u"))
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
            W("-- outvar");
            fa = true; fb = false; nb = null;
            {
            /*@outvar_o*/if (int.TryParse("5", out var zz2a) && zz2a == 5)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@outvar_i*/if (T("out"))
            {
                if (int.TryParse("5", out var zz2b) && zz2b == 5)
                {
                    W("body i");
                }
            }
            }
            {
            /*@outvar_b*/if (int.TryParse("5", out var zz2c) && zz2c == 5)
                if (int.TryParse("5", out var zz2d) && zz2d == 5)
                    W("body b");
            }
            {
            /*@outvar_f*/if (F("out"))
            {
                if (int.TryParse("5", out var zz2e) && zz2e == 5)
                {
                    W("body f");
                }
            }
            }
            {
            /*@outvar_g*/if (int.TryParse("5", out var zz2f) && zz2f == 5)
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
            W("-- pointer");
            fa = true; fb = false; nb = null;
            unsafe {
            /*@pointer_o*/if (*Ptr())
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            unsafe {
            /*@pointer_i*/if (T("out"))
            {
                if (*Ptr())
                {
                    W("body i");
                }
            }
            }
            unsafe {
            /*@pointer_b*/if (*Ptr())
                if (*Ptr())
                    W("body b");
            }
            unsafe {
            /*@pointer_f*/if (F("out"))
            {
                if (*Ptr())
                {
                    W("body f");
                }
            }
            }
            unsafe {
            /*@pointer_g*/if (*Ptr())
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
            W("-- sizeof");
            fa = true; fb = false; nb = null;
            {
            /*@sizeof_o*/if (sizeof(int) == n + 1)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@sizeof_i*/if (T("out"))
            {
                if (sizeof(int) == n + 1)
                {
                    W("body i");
                }
            }
            }
            {
            /*@sizeof_b*/if (sizeof(int) == n + 1)
                if (sizeof(int) == n + 1)
                    W("body b");
            }
            {
            /*@sizeof_f*/if (F("out"))
            {
                if (sizeof(int) == n + 1)
                {
                    W("body f");
                }
            }
            }
            {
            /*@sizeof_g*/if (sizeof(int) == n + 1)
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
            W("-- range");
            fa = true; fb = false; nb = null;
            {
            /*@range_o*/if (arr[0..1][0])
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@range_i*/if (T("out"))
            {
                if (arr[0..1][0])
                {
                    W("body i");
                }
            }
            }
            {
            /*@range_b*/if (arr[0..1][0])
                if (arr[0..1][0])
                    W("body b");
            }
            {
            /*@range_f*/if (F("out"))
            {
                if (arr[0..1][0])
                {
                    W("body f");
                }
            }
            }
            {
            /*@range_g*/if (arr[0..1][0])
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
            W("-- dictinit");
            fa = true; fb = false; nb = null;
            {
            /*@dictinit_o*/if (new Dictionary<int, bool> { [1] = T("di") }[1])
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@dictinit_i*/if (T("out"))
            {
                if (new Dictionary<int, bool> { [1] = T("di") }[1])
                {
                    W("body i");
                }
            }
            }
            {
            /*@dictinit_b*/if (new Dictionary<int, bool> { [1] = T("di") }[1])
                if (new Dictionary<int, bool> { [1] = T("di") }[1])
                    W("body b");
            }
            {
            /*@dictinit_f*/if (F("out"))
            {
                if (new Dictionary<int, bool> { [1] = T("di") }[1])
                {
                    W("body f");
                }
            }
            }
            {
            /*@dictinit_g*/if (new Dictionary<int, bool> { [1] = T("di") }[1])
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
            W("-- coll");
            fa = true; fb = false; nb = null;
            {
            /*@coll_o*/if (new List<bool> { T("li") }[0])
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@coll_i*/if (T("out"))
            {
                if (new List<bool> { T("li") }[0])
                {
                    W("body i");
                }
            }
            }
            {
            /*@coll_b*/if (new List<bool> { T("li") }[0])
                if (new List<bool> { T("li") }[0])
                    W("body b");
            }
            {
            /*@coll_f*/if (F("out"))
            {
                if (new List<bool> { T("li") }[0])
                {
                    W("body f");
                }
            }
            }
            {
            /*@coll_g*/if (new List<bool> { T("li") }[0])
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
            W("-- delegatecall");
            fa = true; fb = false; nb = null;
            {
            /*@delegatecall_o*/if (Dg())
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@delegatecall_i*/if (T("out"))
            {
                if (Dg())
                {
                    W("body i");
                }
            }
            }
            {
            /*@delegatecall_b*/if (Dg())
                if (Dg())
                    W("body b");
            }
            {
            /*@delegatecall_f*/if (F("out"))
            {
                if (Dg())
                {
                    W("body f");
                }
            }
            }
            {
            /*@delegatecall_g*/if (Dg())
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
            W("-- condaccessassign");
            fa = true; fb = false; nb = null;
            {
            /*@condaccessassign_o*/if (Bx?.V == true)
            {
                if (T("in"))
                {
                    W("body o");
                }
            }
            }
            {
            /*@condaccessassign_i*/if (T("out"))
            {
                if (Bx?.V == true)
                {
                    W("body i");
                }
            }
            }
            {
            /*@condaccessassign_b*/if (Bx?.V == true)
                if (Bx?.V == true)
                    W("body b");
            }
            {
            /*@condaccessassign_f*/if (F("out"))
            {
                if (Bx?.V == true)
                {
                    W("body f");
                }
            }
            }
            {
            /*@condaccessassign_g*/if (Bx?.V == true)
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
