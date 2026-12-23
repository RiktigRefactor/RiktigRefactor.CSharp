// ATTACK a -
// ATTACK b -
// ATTACK d -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static List<Action> acts = new();
    static List<Func<int, string>> funcs = new();
    class C<Y> { public void I() { } }
    static void G<X>() { }
    static void Main()
    {
        Run<int>(true);
    }
    static void Run<X>(bool c)
    {

        for (int i = 0; i < 2; i++)
        {
            bool d = i == 0;
            /*@a*/if (d)
            {
                T("t");
                acts.Add(G<X>);
            }
            else
            {
                T("f");
                acts.Add(G<X>);
            }
            /*@b*/if (d)
            {
                T("t");
                acts.Add(new C<X>().I);
            }
            else
            {
                T("f");
                acts.Add(new C<X>().I);
            }
            /*@d*/if (d)
            {
                T("t");
                funcs.Add(Convert.ToString);
            }
            else
            {
                T("f");
                funcs.Add(Convert.ToString);
            }
        }
        T(ReferenceEquals(acts[0], acts[1]));
        T(ReferenceEquals(acts[2], acts[3]));
        T(ReferenceEquals(funcs[0], funcs[1]));
    }
}
