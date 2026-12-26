// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static System.Collections.Generic.IEnumerable<int> Go2(int v) {
 var a = /*[a*/v + 1/*]a*/;
 yield return a;
 var b = v + 1;
 yield return b;
 }

    static void Main()
    {
        try
        {
            foreach (var e in Go2(2)) { L(e); }
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
