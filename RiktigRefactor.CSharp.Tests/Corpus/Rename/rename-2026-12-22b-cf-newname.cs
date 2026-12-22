// ATTACK a Get\u00ADEnumerator
// ATTACK b Dis\u00ADpose
// ATTACK c A\u200Ddd
// ATTACK d Decon\u00ADstruct
// ATTACK e Ma\u00ADin
// ATTACK f Get\u00ADAwaiter
// ATTACK g exis\u00ADting
// ATTACK h Sel\u00ADect
// ATTACK i X\u00AD
// ATTACK j \u00ADY
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class Seq : IEnumerable<int>
{
    public IEnumerator<int> /*@a*/Items() { yield return 100; }
    IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 1; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 3; }
    public void /*@c*/Insert(string s) => Console.WriteLine("insert " + s);
    public IEnumerable<string> /*@h*/Map(Func<int, int> f) => new[] { "custom select" };
}
ref struct R { public void /*@b*/Close() => Console.WriteLine("closed"); }
class A { public void /*@d*/Parts(out int x, out int y) { x = 1; y = 2; } }
static class X
{
    public static void Deconstruct(this A a, out int x, out int y) { x = 10; y = 20; }
    public static void Add(this Seq s, object o) => Console.WriteLine("ext add");
    public static System.Runtime.CompilerServices.TaskAwaiter<int> GetAwaiter(this A a) => Task.FromResult(1).GetAwaiter();
}
class B : A { public System.Runtime.CompilerServices.TaskAwaiter<int> /*@f*/Wait() => Task.FromResult(2).GetAwaiter(); }
class P
{
    static int existing = 5;
    static async Task Main2() { await Task.Yield(); }
    static async Task<int> Run() => await new B();
    static void /*@e*/Start() { Console.WriteLine("Start"); }
    static void Main()
    {
        foreach (var x in new Seq()) Console.WriteLine(x);
        var s = new Seq { "a" };
        var (p, q) = new A(); Console.WriteLine(p + q);
        Console.WriteLine(Run().Result);
        int /*@g*/local = 1;
        Console.WriteLine(local + existing);
        foreach (var x in from i in new Seq() select i) Console.WriteLine(x);
        int /*@i*/v1 = 1, /*@j*/v2 = 2; Console.WriteLine(v1 + v2);
    }
}
