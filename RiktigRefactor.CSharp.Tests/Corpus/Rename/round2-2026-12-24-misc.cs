// ATTACK main Main
// ATTACK range z
// ATTACK anon total
// ATTACK len Length
// ATTACK tup total
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class Src<T> { public List<T> Items = new(); }
static class Ext
{
    public static IEnumerable<R> Select<T, R>(this Src<T> s, Func<T, R> f) { foreach (var i in s.Items) { var r = f(i); Console.WriteLine(r); yield return r; } }
    public static IEnumerable<R> Select<T, R>(this IEnumerable<T> s, Func<T, R> f) { foreach (var i in s) { var r = f(i); Console.WriteLine(r); yield return r; } }
}
class Seq { public int Count => 3; public int /*@len*/Size => 2; public int this[int i] => i; }
class A
{
    const int K = 1;
    static async Task Main()
    {
        await Task.Yield();
        Console.WriteLine("A.Main");
        B.Start();
        var s = new Src<int>(); s.Items.Add(1);
        var q = from /*@range*/x in s let y = x * 2 select x + y;
        foreach (var v in q) Console.WriteLine(v);
        int /*@anon*/count = 3;
        var o = new { count };
        Console.WriteLine(o);
        Console.WriteLine(new Seq()[^1]);
        int /*@constlen*/abc = 0;
        Console.WriteLine(nameof(abc).Length + abc);
        int /*@tup*/cnt = 2;
        var tu = (cnt, 5);
        Console.WriteLine(tu.cnt);
    }
}
class B { public static void /*@main*/Start() { Console.WriteLine("B.Start"); } }
