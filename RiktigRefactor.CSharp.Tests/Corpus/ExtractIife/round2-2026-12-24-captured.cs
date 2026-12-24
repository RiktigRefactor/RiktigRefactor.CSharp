// ATTACK gotoa -
// ATTACK single -
// ATTACK twolam -
// ATTACK loopin -
// ATTACK later -
// ATTACK tparam -
// ATTACK tparam2 -
// ATTACK lamthis -
// ATTACK each -
// ATTACK eachnested -
// ATTACK sw -
// ATTACK localfn -
// ATTACK exprlam -
// ATTACK condlam -
// ATTACK tryl -
// ATTACK recur -
using System;
using System.Collections.Generic;
interface IBump { int Bump(); int Value { get; } }
struct Counter : IBump { public int N; public int Bump() { N++; return N * 10; } public int Value => N; }
unsafe class Program
{
    int f = 3;
    static void Show(List<Func<int>> list)
    {
        for (int i = 1; i < list.Count; i++) Console.Write(list[i].Equals(list[0]) + " " + ReferenceEquals(list[i].Target, list[0].Target) + ";");
        Console.WriteLine();
    }
    static void GotoA(int x)
    {
        var list = new List<Func<int>>();
        again:
        /*[gotoa*/list.Add(() => x);/*]gotoa*/
        if (list.Count < 2) goto again;
        Show(list);
    }
    static void Single(int x)
    {
        var list = new List<Func<int>>();
        /*[single*/list.Add(() => x);/*]single*/
        list.Add(list[0]);
        Show(list);
    }
    static void TwoLam(int x)
    {
        var list = new List<Func<int>>();
        /*[twolam*/list.Add(() => x); list.Add(() => x + 1);/*]twolam*/
        Show(list);
    }
    static void LoopIn(int x)
    {
        var list = new List<Func<int>>();
        /*[loopin*/for (int k = 0; k < 2; k++) list.Add(() => x);/*]loopin*/
        Show(list);
    }
    static void Later(int seed)
    {
        /*[later*/int x = seed * 2;/*]later*/
        Func<int> g = () => x++;
        g();
        Console.WriteLine(x);
    }
    static void TParam<T>(T x) where T : IBump
    {
        Action a = () => x.Bump();
        /*[tparam*/a(); Console.WriteLine(x.Value);/*]tparam*/
    }
    static void TParam2<T>(T x) where T : IBump
    {
        Func<int> a = () => x.Value;
        /*[tparam2*/x.Bump(); Console.WriteLine(a());/*]tparam2*/
    }
    void LamThis(int x)
    {
        var list = new List<Func<int>>();
        /*[lamthis*/list.Add(() => x + f);/*]lamthis*/
        Func<int> other = () => f;
        list.Add(other);
        Show(list);
    }
    static void Each(int[] xs)
    {
        var list = new List<Func<int>>();
        foreach (var x in xs)
        {
            /*[each*/list.Add(() => x);/*]each*/
        }
        Show(list);
    }
    static void EachNested(int[] xs)
    {
        var list = new List<Func<int>>();
        foreach (var x in xs)
        {
            int n = 0;
            do
            {
                /*[eachnested*/list.Add(() => x);/*]eachnested*/
            } while (++n < 2);
        }
        Show(list);
    }
    static void Sw(int k)
    {
        var list = new List<Func<int>>();
        for (int r = 0; r < 2; r++)
        switch (k)
        {
            case 1:
                var x = k + 1;
                /*[sw*/list.Add(() => x);/*]sw*/
                break;
        }
        Show(list);
    }
    static void LocalFn(int x)
    {
        var list = new List<Func<int>>();
        void Add() { /*[localfn*/list.Add(() => x);/*]localfn*/ }
        Add(); Add();
        Show(list);
    }
    static void ExprLam(int x)
    {
        var list = new List<Func<int>>();
        list.Add(/*[exprlam*/() => x/*]exprlam*/);
        list.Add(list[0]);
        Show(list);
    }
    static void CondLam(int x)
    {
        var list = new List<Func<int>>();
        int n = 0;
        while (n++ < 2) { /*[condlam*/list.Add(() => n);/*]condlam*/ }
        Show(list);
    }
    static void TryL(int x)
    {
        var list = new List<Func<int>>();
        int tries = 0;
        while (true)
        {
            try { tries++; /*[tryl*/list.Add(() => x);/*]tryl*/ if (tries < 2) throw new Exception(); break; }
            catch { }
        }
        Show(list);
    }
    static List<Func<int>> acc = new();
    static void Recur(int x, int depth)
    {
        /*[recur*/acc.Add(() => x);/*]recur*/
        if (depth > 0) Recur(x, depth - 1); else Show(acc);
    }
    static void Main()
    {
        GotoA(1); Single(1); TwoLam(1); LoopIn(1); Later(2);
        TParam(new Counter()); TParam2(new Counter());
        new Program().LamThis(1); Each(new[] { 1, 2 }); EachNested(new[] { 1, 2 }); Sw(1); LocalFn(1); ExprLam(1); CondLam(1); TryL(1); Recur(1, 1);
    }
}
