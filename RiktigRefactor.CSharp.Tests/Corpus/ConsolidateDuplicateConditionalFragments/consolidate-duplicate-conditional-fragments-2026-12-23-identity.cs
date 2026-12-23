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
// ATTACK m -
// ATTACK n -
// ATTACK o -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void T(object? o) => Console.WriteLine(o);

    static List<Action> acts = new();
    static List<object> objs = new();
    static List<System.Linq.Expressions.Expression<Func<int>>> exprs = new();
    static void M() { }
    static void G<X>() { }
    static void Main()
    {
        Run(true);
    }
    static void Run(bool c)
    {

        for (int i = 0; i < 2; i++)
        {
            bool d = i == 0;
            /*@a*/if (d)
            {
                T("t");
                acts.Add(() => { });
            }
            else
            {
                T("f");
                acts.Add(() => { });
            }
            /*@b*/if (d)
            {
                T("t");
                acts.Add(delegate { });
            }
            else
            {
                T("f");
                acts.Add(delegate { });
            }
            /*@d*/if (d)
            {
                T("t");
                acts.Add(M);
            }
            else
            {
                T("f");
                acts.Add(M);
            }
            /*@e*/if (d)
            {
                T("t");
                objs.Add(from q in new[] { 1 } select q);
            }
            else
            {
                T("f");
                objs.Add(from q in new[] { 1 } select q);
            }
            /*@f*/if (d)
            {
                T("t");
                { void L() { } acts.Add(L); }
            }
            else
            {
                T("f");
                { void L() { } acts.Add(L); }
            }
            /*@g*/if (d)
            {
                T("t");
                { static void L() { } acts.Add(L); }
            }
            else
            {
                T("f");
                { static void L() { } acts.Add(L); }
            }
            /*@h*/if (d)
            {
                T("t");
                acts.Add(Outer);
            }
            else
            {
                T("f");
                acts.Add(Outer);
            }
            /*@i*/if (d)
            {
                T("t");
                acts.Add(new Action(M));
            }
            else
            {
                T("f");
                acts.Add(new Action(M));
            }
            /*@j*/if (d)
            {
                T("t");
                objs.Add(new { A = 1 });
            }
            else
            {
                T("f");
                objs.Add(new { A = 1 });
            }
            /*@k*/if (d)
            {
                T("t");
                objs.Add("lit" + i);
                objs.Add("lit");
            }
            else
            {
                T("f");
                objs.Add("lit" + i);
                objs.Add("lit");
            }
            /*@l*/if (d)
            {
                T("t");
                acts.Add(static () => { });
            }
            else
            {
                T("f");
                acts.Add(static () => { });
            }
            /*@m*/if (d)
            {
                T("t");
                exprs.Add(() => 1);
            }
            else
            {
                T("f");
                exprs.Add(() => 1);
            }
            /*@n*/if (d)
            {
                T("t");
                objs.Add((int[])[1, 2, 3]);
            }
            else
            {
                T("f");
                objs.Add((int[])[1, 2, 3]);
            }
            /*@o*/if (d)
            {
                T("t");
                acts.Add(G<int>);
            }
            else
            {
                T("f");
                acts.Add(G<int>);
            }
        }
        T(new HashSet<Action>(acts).Count);
        for (int i = 0; i + 1 < acts.Count; i += 2) T(ReferenceEquals(acts[i], acts[i + 1]) + " " + acts[i].Equals(acts[i + 1]));
        for (int i = 0; i + 1 < objs.Count; i += 2) T(ReferenceEquals(objs[i], objs[i + 1]));
        static void Outer() { }
    }
}
