// ATTACK a Fresh
#nullable enable
#pragma warning disable
using System; using System.Collections.Generic; using System.Linq;
enum E { A, B }
class MyD : Dictionary<int, string> { public MyD() { P.Log("made"); } }
static class X { public static T[] Mut<T>(this T[] a) { a[0] = a[^1]; return a; } public static int Self(this int i) => i + 1; }
class P
{
    const int K = 7;
    public static void Log(object? o) => Console.WriteLine(o is Array a ? string.Join(",", a.Cast<object>()) : o ?? "null");
    static int Side() { Log("side"); return 1; }
    
    static T F<T>(ref T t) { var o = t; t = default!; return o; }
    static T G<T>(in T t) { System.Runtime.CompilerServices.Unsafe.AsRef(in t) = default!; return t; }
    static object H<T>(T[] t) { var s = string.Join(",", t); t[0] = default!; return s; }
    static object H<A, B>(Dictionary<A, B> t) where A : notnull { var s = t.Count; t.Clear(); return s; }
    class C
    {
        static int plain = 3;
        static int Side() { P.Log("side"); return 1; }
        public static object? Run(int i) => /*[a*/new Dictionary<int, int[]> { [1] = new[] { 1 } }/*]a*/.GetEnumerator();
    }
    static void Main()
    {
        for (var i = 0; i < 4; i++)
        {
            try { Log(C.Run(i % 3)); } catch (Exception e) { Log(e.GetType().Name); }
            Log("next");
        }
    }
}
