// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void T(object s) => Console.WriteLine(s);
    static event Action? Ev;
    static void Main()
    {
        var set = new HashSet<Delegate>();
        var acts = new List<Func<int>>();
        for (int i = 0; i < 6; i++)
        {
            int t = i * 10;
            if (i % 2 == 0)
            {
                int w = i;
                acts.Add(() => w + t);
            }
            else
            {
                continue;
            }
            /*@a*/set.Add(() => T("x"));
            if (i % 4 == 0)
            {
                T("four");
            }
            else
            {
                continue;
            }
            /*@b*/acts.Add(() => t + i);
            if (i == 0)
            {
                throw new Exception();
            }
            else
            {
                int x = 1;
                T(x);
            }
            /*@c*/acts.Add(() => { int x = 5; return x + t; });
        }
        T(set.Count);
        T(string.Join(",", acts.Select(f => f())));
        for (int i = 0; i < 4; i++)
        {
            if (i % 2 == 0)
            {
                T("even");
            }
            else
            {
                goto next;
            }
            /*@d*/T((from q in new[] { 1, 2, 3 } where q > i select q * 2).Sum());
            if (i % 2 == 0)
            {
                T("even");
            }
            else
            {
                goto next;
            }
            /*@e*/{ int Loc(int z) => z + i; T(Loc(1)); Ev += delegate { T("ev"); }; }
            if (i == 0)
            {
                T("zero");
            }
            else
            {
                break;
            }
            /*@f*/Ev -= static () => T("never");
        next:;
        }
        Ev?.Invoke();
    }
}
