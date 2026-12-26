// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static void F()
    {
        var fns = new List<Func<int>>();
        for (int i = 0; i < 3; i++)
        {
            /*@a*/if (i != 1)
            {
                int v = i;
                fns.Add(() => v++);
            }
            continue;
        }
        foreach (var f in fns) L(f() + f());
    }
    static void G()
    {
        var fns = new List<Func<int>>();
        int i = 0;
        while (true)
        {
            i++;
            /*@b*/if (i < 4)
            {
                int v = i;
                fns.Add(() => v++);
            }
            else
            {
                break;
            }
        }
        foreach (var f in fns) L(f() + f());
    }
    static void H()
    {
        var fns = new List<Func<int>>();
        for (int i = 0; i < 4; i++)
            switch (i % 2)
            {
                case 0:
                    /*@c*/if (i > 5)
                    {
                        break;
                    }
                    else
                    {
                        int v = i;
                        fns.Add(() => v++);
                    }
                    break;
                default:
                    break;
            }
        foreach (var f in fns) L(f() + f());
    }
    static void I()
    {
        var fns = new List<Func<int>>();
        int i = 0;
        again:
        i++;
        /*@d*/if (i < 4)
        {
            int v = i;
            fns.Add(() => v++);
        }
        else
        {
            foreach (var f in fns) L(f() + f());
            return;
        }
        goto again;
    }
    static void Main() { F(); G(); H(); I(); }
}
