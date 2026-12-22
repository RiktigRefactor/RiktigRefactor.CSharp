// ATTACK a N2.Q
// ATTACK b N2.Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using N0;
using N1;
namespace N0
{
    public class O { }
    public class L : IEnumerable { public IEnumerator GetEnumerator() => throw new Exception(); }
    public static class Hold { public static int x; }
}
namespace N1
{
    public static class P
    {
        public static int /*@a*/Twice(this int x) => 2 * x;
        public static int /*@b*/Thrice(int x) => 3 * x;
    }
}
namespace N2
{
    public static class Q { }
    public static class Near
    {
        public static IEnumerator<int> GetEnumerator(this O o) { yield return 1; }
        public static void Deconstruct(this O o, out int a, out int b) { a = 1; b = 2; }
        public static TaskAwaiter<int> GetAwaiter(this O o) => Task.FromResult(1).GetAwaiter();
        public static void Add(this L l, int x) => Console.WriteLine("near Add");
        public static O Select(this O o, Func<int, int> f) { Console.WriteLine("near Select " + f(1)); return o; }
        public static ref int GetPinnableReference(this O o) { Console.WriteLine("near pin"); return ref Hold.x; }
        public static void Plain(this O o) { Console.WriteLine("near plain"); }
        extension(O o) { public static O operator +(O a, O b) { Console.WriteLine("near +"); return a; } public int Prop => 1; }
    }
}
static class Far
{
    public static IEnumerator<int> GetEnumerator(this object o) { yield return 100; }
    public static void Deconstruct(this object o, out int a, out int b) { a = 100; b = 200; }
    public static TaskAwaiter<int> GetAwaiter(this object o) => Task.FromResult(100).GetAwaiter();
    public static void Add(this object l, int x) => Console.WriteLine("far Add");
    public static object Select(this object o, Func<int, int> f) { Console.WriteLine("far Select " + f(1)); return o; }
    public static ref int GetPinnableReference(this object o) { Console.WriteLine("far pin"); return ref Hold.x; }
    public static void Plain(this object o) { Console.WriteLine("far plain"); }
    extension(object o) { public static object operator +(object a, object b) { Console.WriteLine("far +"); return a; } public int Prop => 100; }
}
//// FILE Use.cs
using System;
using System.Threading.Tasks;
using N0;
using N1;
class Prog
{
    static unsafe void Main()
    {
        var o = new O();
        Console.WriteLine(5.Twice() + P.Thrice(1));
        foreach (var x in o) Console.WriteLine(x);
    }
    static async Task<int> Run(O o) => await o;
}
