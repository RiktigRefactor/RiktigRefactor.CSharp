// ATTACK span V
// ATTACK refprop V
// ATTACK refcond V
// ATTACK hat V
// ATTACK multi V
// ATTACK paren V
// ATTACK bang V
// ATTACK tupitem V
// ATTACK inl V
// ATTACK refidx V
// ATTACK lst V
// ATTACK spanshow V
// ATTACK condval V
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
struct Cnt
{
    public int N;
    public void Inc() { N++; }
    public readonly void Show(Action a) { a(); Console.WriteLine("show " + N); }
}
[InlineArray(2)]
struct Two { Cnt _e; }
class Refs
{
    Cnt[] _a = new Cnt[2];
    public ref Cnt this[int i] => ref _a[i];
    public ref Cnt First => ref _a[0];
    public int Sum => _a[0].N + _a[1].N;
}
static class Program
{
    static void Main()
    {
        var arr = new Cnt[2];
        var grid = new Cnt[1, 1];
        var refs = new Refs();
        var tp = (new Cnt(), 1);
        var two = new Two();
        var list = new List<Cnt> { new Cnt() };
        Cnt a = new Cnt(), b = new Cnt();
        bool c = arr.Length > 1;
        Span<Cnt> sp = arr;
        /*[span*/sp[0]/*]span*/.Inc();
        Console.WriteLine(arr[0].N);
        /*[refprop*/refs.First/*]refprop*/.Inc();
        Console.WriteLine(refs.Sum);
        /*[refcond*/(c ? ref a : ref b)/*]refcond*/.Inc();
        Console.WriteLine(a.N + b.N);
        /*[hat*/arr[^1]/*]hat*/.Inc();
        Console.WriteLine(arr[1].N);
        /*[multi*/grid[0, 0]/*]multi*/.Inc();
        Console.WriteLine(grid[0, 0].N);
        /*[paren*/(a)/*]paren*/.Inc();
        Console.WriteLine(a.N);
        /*[bang*/a!/*]bang*/.Inc();
        Console.WriteLine(a.N);
        /*[tupitem*/tp.Item1/*]tupitem*/.Inc();
        Console.WriteLine(tp.Item1.N);
        /*[inl*/two[1]/*]inl*/.Inc();
        Console.WriteLine(two[1].N);
        /*[refidx*/refs[1]/*]refidx*/.Inc();
        Console.WriteLine(refs.Sum);
        /*[lst*/CollectionsMarshal.AsSpan(list)[0]/*]lst*/.Inc();
        Console.WriteLine(list[0].N);
        /*[spanshow*/CollectionsMarshal.AsSpan(list)[0]/*]spanshow*/.Show(() => list[0] = new Cnt { N = 40 });
        /*[condval*/(c ? a : b)/*]condval*/.Show(() => a.N = 90);
    }
}
