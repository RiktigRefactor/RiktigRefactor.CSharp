// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
using System.Linq;
using N1;
namespace N0 { public class O { } }
namespace N1
{
    using N0;
    public static class Helper { public static int V() => 1; }
    public static class Near
    {
        public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this O o) { yield return 1; }
        public static void Deconstruct(this O o, out int a, out int b) { a = 1; b = 2; }
        public static int Ext(this int x) => x + 1;
    }
}
namespace N9
{
    public static class Far
    {
        public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this object o) { yield return 100; }
        public static void Deconstruct(this object o, out int a, out int b) { a = 100; b = 200; }
    }
}
class P
{
    public static int /*@a*/A() => Helper.V();
    public static int /*@b*/B() => new[] { 1, 2 }.Sum();
    public static int /*@c*/C() => 5.Ext();
    public static int /*@d*/D() => new[] { 1, 2 }.Select(x => x).First();
    static void Main() { Console.WriteLine(A() + B() + C() + D()); Q.Run(); }
}
//// FILE Q.cs
using N0;
using N9;
class Q
{
    public static void Run()
    {
        var o = new O();
        foreach (var x in o) System.Console.WriteLine(x);
        var (a, b) = o; System.Console.WriteLine(a + b);
        var arr = new[] { 3, 1, 2 };
        System.Array.Reverse(arr);
        System.Console.WriteLine(arr[0]);
    }
}
