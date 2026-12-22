// ATTACK a N2
// ATTACK b N2
// ATTACK c A
// ATTACK d N2
using System;
using System.Collections.Generic;
using A;
class Foo { }
namespace A
{
    static class X
    {
        public static IEnumerator<int> GetEnumerator(this Foo f) { yield return 1; }
        public static void Deconstruct(this Foo f, out int a, out int b) { a = 1; b = 1; }
        public static void Add(this List<string> l, int x) => l.Add("A" + x);
        public static System.Runtime.CompilerServices.TaskAwaiter<int> GetAwaiter(this Foo f) => System.Threading.Tasks.Task.FromResult(1).GetAwaiter();
    }
}
namespace /*@a*/N1
{
    static class Y
    {
        public static IEnumerator<int> GetEnumerator(this Foo f) { yield return 2; }
        public static void Deconstruct(this Foo f, out int a, out int b) { a = 2; b = 2; }
        public static void Add(this List<string> l, int x) => l.Add("N1" + x);
        public static System.Runtime.CompilerServices.TaskAwaiter<int> GetAwaiter(this Foo f) => System.Threading.Tasks.Task.FromResult(2).GetAwaiter();
    }
}
namespace /*@c*/N3 { class Unrelated { } }
namespace Outer.N2 { class U2 { } }
namespace Outer./*@d*/N4 { class U4 { } }
namespace Outer { namespace /*@b*/N5 { class U5 { } } }
namespace N2
{
    class P
    {
        static async System.Threading.Tasks.Task<int> R() => await new Foo();
        static void Main()
        {
            foreach (var x in new Foo()) Console.WriteLine(x);
            var (a, b) = new Foo(); Console.WriteLine(a + b);
            var l = new List<string> { 5 }; Console.WriteLine(l[0]);
            Console.WriteLine(R().Result);
        }
    }
}
