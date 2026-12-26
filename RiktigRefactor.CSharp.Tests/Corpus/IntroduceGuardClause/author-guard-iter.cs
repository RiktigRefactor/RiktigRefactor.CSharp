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
    static void L(object o) => Console.WriteLine(o);
    static IEnumerable<int> F(bool a) { yield return 1;
        /*@a*/if (a)
        {
            yield return 2;
        }
        yield break;
    }
    static IEnumerable<int> G(bool a)
    {
        /*@b*/if (a)
        {
            yield return 2;
        }
        else
        {
            yield break;
        }
        yield return 3;
    }
    static async System.Threading.Tasks.Task<int> H(bool a)
    {
        /*@c*/if (await System.Threading.Tasks.Task.FromResult(a))
        {
            L("x");
        }
        return await System.Threading.Tasks.Task.FromResult(3);
    }
    static ref int R(bool a)
    {
        /*@d*/if (a)
        {
            s++;
        }
        return ref s;
    }
    static int s;
    static void Main() { foreach (var a in new[] { true, false }) { L(string.Join(",", F(a))); L(string.Join(",", G(a))); L(H(a).Result); R(a) += 2; L(s); Action<bool> l = q =>
        {
            /*@e*/if (q)
            {
                L("lam");
            }
            return;
        }; l(a); V(a); } }
    static void V(bool a)
    {
        /*@f*/if (a)
        {
            L("v");
        }
        else
        {
            return;
        }
        L("w");
    }
}
