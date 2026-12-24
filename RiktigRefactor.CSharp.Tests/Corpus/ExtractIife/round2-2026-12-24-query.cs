// ATTACK q -
// ATTACK q2 -
// ATTACK anon -
// ATTACK lf -
// ATTACK pc -
using System;
using System.Collections.Generic;
using System.Linq;
class Holder(int seed)
{
    public void Wire(int x, List<Func<int>> list)
    {
        /*[pc*/list.Add(() => x + seed);/*]pc*/
        list.Add(() => seed);
    }
}
class Program
{
    int f = 2;
    static Func<int> Wrap(Func<int> g) => g;
    static void Show(List<Func<int>> list)
    {
        for (int i = 1; i < list.Count; i++) Console.Write(list[i].Equals(list[0]) + " " + ReferenceEquals(list[i].Target, list[0].Target) + ";");
        Console.WriteLine();
    }
    static void Q(int x)
    {
        var list = (from i in new[] { 1, 2 } select /*[q*/Wrap(() => x)/*]q*/).ToList();
        Show(list);
    }
    static void Q2(int x)
    {
        var list = (from i in new[] { 1, 2 }
                    let w = /*[q2*/Wrap(() => x)/*]q2*/
                    select w).ToList();
        Show(list);
    }
    static void Anon(int x)
    {
        var list = new List<Func<int>>();
        Action add = delegate
        {
            /*[anon*/list.Add(() => x);/*]anon*/
        };
        add(); add();
        Show(list);
    }
    void Lf(int x)
    {
        var list = new List<Func<int>>();
        /*[lf*/list.Add(() => x + f);/*]lf*/
        int Other() => f;
        list.Add(Other);
        Show(list);
    }
    static void Main()
    {
        Q(1); Q2(1); Anon(1); new Program().Lf(1);
        var l = new List<Func<int>>(); new Holder(3).Wire(1, l); Show(l);
    }
}
