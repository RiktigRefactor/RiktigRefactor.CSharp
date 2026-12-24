// ATTACK lambda -
// ATTACK anon -
// ATTACK locfn -
// ATTACK query -
// ATTACK nestedlam -
// ATTACK incond -
// ATTACK async -
// ATTACK exprtree -
// ATTACK methodgroup -
// ATTACK boxed -
// ATTACK structcopy -
// ATTACK tostr -
// ATTACK none -
// ATTACK iter -
// ATTACK staticlam -
// ATTACK switchlam -
// ATTACK linqmeth -
// ATTACK defarg -
// ATTACK writecap -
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
    const int K = 1;

    static int cnt;
    static bool Next(out int v) { v = ++cnt; return true; }
    static bool Reg(List<Func<int>> fs, Func<int> f) { fs.Add(f); return true; }
    static Func<int> Const(int v) => () => v;
    struct H { public int V; public int Get() => V; }

    static void Main()
    {

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@lambda*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(() => t);
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@anon*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(delegate { return t; });
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@locfn*/if (T("a"))
            {
                if (Next(out var t))
                {
                    int LF() => t; fs.Add(LF);
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@query*/if (T("a"))
            {
                if (Next(out var t))
                {
                    var q = from z in new[] { 1 } select z + t; fs.Add(q.First);
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@nestedlam*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(() => ((Func<int>)(() => t))());
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@incond*/if (T("a"))
            {
                if (Next(out var t) && Reg(fs, () => t))
                {
                    W(t);
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@async*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(() => System.Threading.Tasks.Task.Run(async () => { await System.Threading.Tasks.Task.Yield(); return t; }).Result);
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@exprtree*/if (T("a"))
            {
                if (Next(out var t))
                {
                    System.Linq.Expressions.Expression<Func<int>> e = () => t; fs.Add(e.Compile());
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@methodgroup*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(t.GetHashCode);
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@boxed*/if (T("a"))
            {
                if (Next(out var t))
                {
                    object bo = t; fs.Add(() => (int)bo);
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@structcopy*/if (T("a"))
            {
                if (Next(out var t))
                {
                    var h = new H { V = t }; fs.Add(h.Get);
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@tostr*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(new Func<int>(t.GetHashCode));
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@none*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(Const(t));
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@iter*/if (T("a"))
            {
                if (Next(out var t))
                {
                    IEnumerable<int> It() { yield return t; } fs.Add(() => It().First());
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@staticlam*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(static () => 1); W(t);
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@switchlam*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(t switch { _ => () => t });
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@linqmeth*/if (T("a"))
            {
                if (Next(out var t))
                {
                    fs.Add(() => new[] { 1 }.Select(z => z + t).First());
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@defarg*/if (T("a"))
            {
                if (Next(out var t))
                {
                    int LF2(int z = 0) { return t + z; } fs.Add(() => LF2());
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

        {
            cnt = 0; var fs = new List<Func<int>>();
        L:
            /*@writecap*/if (T("a"))
            {
                if (Next(out var t))
                {
                    Action wr = () => t += 100; fs.Add(() => { wr(); return t; });
                }
            }
            if (cnt < 3) goto L;
            foreach (var f in fs) W(f());
        }

    }
}
