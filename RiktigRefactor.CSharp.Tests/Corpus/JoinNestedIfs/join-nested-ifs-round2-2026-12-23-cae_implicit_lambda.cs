// ATTACK basector -
// ATTACK extrecv -
// ATTACK ctor -
// ATTACK ctornew -
// ATTACK idxget -
// ATTACK idxset -
// ATTACK collinit -
// ATTACK collexpr -
// ATTACK foreach -
// ATTACK ext14 -
// ATTACK query -
// ATTACK querywhere -
// ATTACK hole -
// ATTACK localfn -
// ATTACK lamdef -
// ATTACK objinit -
// ATTACK named -
// ATTACK two1 -
// ATTACK two2 -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Collections;

static class X
{
    public static T Check<T>(this T v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("ext:" + e); return v; }
    public static IEnumerator<int> GetEnumerator(this Src s, [CallerArgumentExpression("s")] string e = "") { Console.WriteLine("enum:" + e); yield return 1; }
    public static void Deconstruct(this Src s, out int a, out int b, [CallerArgumentExpression("s")] string e = "") { Console.WriteLine("dec:" + e); a = b = 0; }
    public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this Src s, [CallerArgumentExpression("s")] string e = "") { Console.WriteLine("await:" + e); return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); }
    public static Src Select(this Src s, Func<int, int> f, [CallerArgumentExpression("f")] string e = "") { Console.WriteLine("select:" + e); f(1); return s; }
    public static Src Where(this Src s, Func<int, bool> f, [CallerArgumentExpression("f")] string e = "") { Console.WriteLine("where:" + e); f(1); return s; }
    extension(Src s)
    {
        public Src Ext14([CallerArgumentExpression(nameof(s))] string e = "") { Console.WriteLine("ext14:" + e); return s; }
    }
}
class Src
{
    public Action? A;
    public Src() { }
    public Src(Action a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("ctor:" + e); a(); }
    public int this[Action a, [CallerArgumentExpression("a")] string e = ""] { get { Console.WriteLine("idx:" + e); a(); return 0; } set { Console.WriteLine("idxset:" + e); a(); } }
    public int this[int a, [CallerArgumentExpression("a")] string e = ""] { get { Console.WriteLine("idxi:" + e); return 0; } set { Console.WriteLine("idxiset:" + e); } }
    public static Src Make(Action a) { a(); return new Src(); }
    public static Src Of(int a) { return new Src(); }
}
class Coll : IEnumerable
{
    public void Add(Action a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("add:" + e); a(); }
    public void Add(int a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("addi:" + e); }
    public IEnumerator GetEnumerator() { yield break; }
}
class Derived : Src
{
    public Derived(bool p, bool q) : base(() =>
    {
        /*@basector*/if (p)
        {
            if (q)
            {
                Console.WriteLine("base body");
            }
        }
    }) { }
}
[InterpolatedStringHandler]
ref struct Hnd
{
    public Hnd(int a, int b) { }
    public void AppendLiteral(string s) { }
    public void AppendFormatted<T>(T v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("hole:" + e); }
}

partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }

    static void Hn(Hnd h) { }

    static void Main()
    {

        bool p = true, q = true; var src = new Src();
        ((Action)(() =>
        {
            /*@extrecv*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        })).Check()();
        _ = new Src(() =>
        {
            /*@ctor*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        });
        Src s2 = new(() =>
        {
            /*@ctornew*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        });
        _ = src[() =>
        {
            /*@idxget*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        }];
        src[() =>
        {
            /*@idxset*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        }] = 1;
        _ = new Coll { () =>
        {
            /*@collinit*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        } };
        Coll c2 = [() =>
        {
            /*@collexpr*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        }];
        foreach (var z in Src.Make(() =>
        {
            /*@foreach*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        })) { }
        Src.Make(() =>
        {
            /*@ext14*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        }).Ext14();
        var qq = from z in src select ((Func<int>)(() =>
        {
            /*@query*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
            return z;
        }))();
        var qw = from z in src where ((Func<bool>)(() =>
        {
            /*@querywhere*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
            return true;
        }))() select z;
        Hn($"{(Action)(() =>
        {
            /*@hole*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        })}");
        LocalCheck(() =>
        {
            /*@localfn*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        });
        void LocalCheck(Action a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("local:" + e); a(); }
        var lf = (Action a, [CallerArgumentExpression("a")] string e = "") => { Console.WriteLine("lamdef:" + e); a(); };
        lf(() =>
        {
            /*@lamdef*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        });
        _ = new Derived(true, true);
        _ = new Src { A = (() =>
        {
            /*@objinit*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        }) }.Check();
        Named(e: "x", a: () =>
        {
            /*@named*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        });
        Two(() =>
        {
            /*@two1*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        }, () =>
        {
            /*@two2*/if (p)
            {
                if (q)
                {
                    W("body");
                }
            }
        });
        void Named(Action a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("named:" + e); a(); }
        void Two(Action a, Action b, [CallerArgumentExpression("b")] string e = "") { Console.WriteLine("two:" + e); a(); b(); }

    }
}
