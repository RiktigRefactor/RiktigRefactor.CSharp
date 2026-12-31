// ATTACK a System.Runtime.InteropServices.CollectionsMarshal
// ATTACK b System.Runtime.InteropServices.CollectionsMarshal
using System; using System.Collections.Generic;
class P
{
    public static void /*@a*/SetCount<T>(List<T> l, int n) { Console.WriteLine("SetCount"); for (int i = 0; i < n; i++) l.Add(default!); }
    public static Span<T> /*@b*/AsSpan<T>(List<T>? l) { Console.WriteLine("AsSpan"); return new T[9]; }
    static void Main() { int x = 1; List<int> l = [x, 2]; Console.WriteLine(l.Count + " " + l[0]); var z = new List<int>(); SetCount(z, 1); AsSpan(z); }
}
namespace System.Runtime.InteropServices { public static class CollectionsMarshal { public static void Other() { } } }
