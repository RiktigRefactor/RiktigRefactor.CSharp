// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class It {
 public int V;
 public System.Collections.Generic.IEnumerable<int> Go() {
 var a = /*[a*/V + 1/*]a*/;
 yield return a;
 var b = V + 1;
 yield return b;
 }
 }

    static void Main()
    {
        try
        {
            var it = new It(); foreach (var e in it.Go()) { L(e); it.V = 5; }
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
