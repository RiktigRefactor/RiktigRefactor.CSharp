// ATTACK lam -
// ATTACK forcap -
// ATTACK localfn -
// ATTACK iter -
// ATTACK later -
// ATTACK paramlam -
// ATTACK constlam -
using System;
using System.Collections.Generic;
static class Program
{
    static IEnumerable<int> It(int p)
    {
        var /*@iter*/q = p;
        yield return q;
        yield return q + 1;
    }
    static Func<int> Mk(int p)
    {
        Func<int> f;
        {
            var /*@paramlam*/y = p;
            f = () => y;
        }
        p = 50;
        return f;
    }
    static void Main()
    {
        int x = 1;
        Func<int> f;
        {
            var /*@lam*/y = x;
            f = () => y;
        }
        x = 2;
        Console.WriteLine(f());
        var acts = new List<Func<int>>();
        for (int i = 0; i < 3; i++)
        {
            var /*@forcap*/c = i;
            acts.Add(() => c);
        }
        foreach (var a in acts) Console.Write(a());
        Console.WriteLine();
        int z = 5;
        Func<int> g;
        {
            var /*@localfn*/w = z;
            int L() => w;
            g = L;
        }
        z = 6;
        Console.WriteLine(g());
        foreach (var v in It(3)) Console.Write(v);
        Console.WriteLine();
        int k = 1;
        {
            var /*@later*/m = k;
            Console.WriteLine(m);
        }
        k = 2;
        Console.WriteLine(Mk(7)());
        int n = 4;
        Func<int> h;
        while (true)
        {
            var /*@constlam*/u = n;
            h = () => u;
            break;
        }
        n++;
        Console.WriteLine(h());
    }
}
