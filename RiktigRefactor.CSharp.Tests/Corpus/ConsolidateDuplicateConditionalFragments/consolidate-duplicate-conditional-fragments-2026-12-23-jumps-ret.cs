// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int[] arr = new int[2];
    static int V(bool c)
    {
        int r = 0;
        /*@b*/if (c)
        {
            r = 1;
            return r++ + r;
        }
        else
        {
            r = 2;
            return r++ + r;
        }
    }
    static IEnumerable<int> It(bool c)
    {
        int r = 0;
        /*@d*/if (c)
        {
            r = 1;
            yield return r;
        }
        else
        {
            r = 2;
            yield return r;
        }
        try
        {
            /*@e*/if (c)
            {
                r += 1;
                yield return r;
            }
            else
            {
                r += 2;
                yield return r;
            }
        }
        finally { T("fin"); }
        /*@f*/if (c)
        {
            r += 1;
            yield break;
        }
        else
        {
            r += 2;
            yield break;
        }
    }
    static void Main()
    {
        Run(true) += 10; Run(false) += 100; T(arr[0] + " " + arr[1]); T(V(true)); T(V(false)); foreach (var q in It(true)) T(q); foreach (var q in It(false)) T(q);
    }
    static ref int Run(bool c)
    {

        /*@a*/if (c)
        {
            arr[0]++;
            return ref arr[0];
        }
        else
        {
            arr[1]++;
            return ref arr[0];
        }
    }
}
