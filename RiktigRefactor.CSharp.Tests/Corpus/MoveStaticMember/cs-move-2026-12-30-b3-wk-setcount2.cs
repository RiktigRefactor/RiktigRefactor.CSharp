// ATTACK a System.Runtime.InteropServices.CollectionsMarshal
using System; using System.Collections.Generic;
class P
{
    public static void /*@a*/SetCount<T>(List<T> l, int n) { Console.WriteLine("SetCount"); for (int i = 0; i < n; i++) l.Add(default!); }
    static void Main() { int x = 1; List<int> l = [x, 2]; Console.WriteLine(l.Count + " " + l[0]); var z = new List<int>(); SetCount(z, 1); }
}
namespace System.Runtime.InteropServices { public static class CollectionsMarshal { public static Span<T> AsSpan<T>(System.Collections.Generic.List<T>? l) { Console.WriteLine("AsSpan"); return new T[9]; } } }
