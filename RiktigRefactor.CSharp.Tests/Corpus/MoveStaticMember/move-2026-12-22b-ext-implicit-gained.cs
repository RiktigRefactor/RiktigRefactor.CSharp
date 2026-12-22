// ATTACK a N1.Q
// ATTACK b N1.Q
// ATTACK c N1.Q
// ATTACK d N1.Q
// ATTACK e N1.Q
// ATTACK f N1.Q
// ATTACK g N1.Q
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
namespace N1
{
    public class O { }
    public static class Q { }
    public static class Hold { public static int x; }
    public class L : System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => throw new Exception(); }
    namespace Sub
    {
        class Prog
        {
            static unsafe void Main()
            {
                var o = new O();
                foreach (var x in o) Console.WriteLine(x);
                var (a, b) = o; Console.WriteLine(a + b);
                Console.WriteLine(Run(o).Result);
                var l = new L { 5 };
                var r = from x in o select x + 1;
                fixed (int* p = o) { }
                o.Plain();
            }
            static async Task<int> Run(O o) => await o;
        }
    }
}
namespace N3
{
    using N1;
    public static class P
    {
        public static IEnumerator<int> /*@a*/GetEnumerator(this O o) { yield return 1; }
        public static void /*@b*/Deconstruct(this O o, out int a, out int b) { a = 1; b = 2; }
        public static TaskAwaiter<int> /*@c*/GetAwaiter(this O o) => Task.FromResult(1).GetAwaiter();
        public static void /*@d*/Add(this L l, int x) => Console.WriteLine("near Add");
        public static O /*@e*/Select(this O o, Func<int, int> f) { Console.WriteLine("near Select " + f(1)); return o; }
        public static ref int /*@f*/GetPinnableReference(this O o) { Console.WriteLine("near pin"); return ref Hold.x; }
        public static void /*@g*/Plain(this O o) { Console.WriteLine("near plain"); }
    }
}
static class Far
{
    public static IEnumerator<int> GetEnumerator(this object o) { yield return 100; }
    public static void Deconstruct(this object o, out int a, out int b) { a = 100; b = 200; }
    public static TaskAwaiter<int> GetAwaiter(this object o) => Task.FromResult(100).GetAwaiter();
    public static void Add(this object l, int x) => Console.WriteLine("far Add");
    public static object Select(this object o, Func<int, int> f) { Console.WriteLine("far Select " + f(1)); return o; }
    public static ref int GetPinnableReference(this object o) { Console.WriteLine("far pin"); return ref N1.Hold.x; }
    public static void Plain(this object o) { Console.WriteLine("far plain"); }
}
