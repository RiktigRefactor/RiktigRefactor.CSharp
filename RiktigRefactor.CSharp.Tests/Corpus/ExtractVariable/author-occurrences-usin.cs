// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class Dd : IDisposable {
 public int V;
 public void Dispose() => V = 9;
 }
 static string Us(Dd d) {
 var k = /*[a*/d.V + 1/*]a*/;
 using (d) {
 k++;
 }
 return k + " " + (d.V + 1);
 }

    static void Main()
    {
        try
        {
            L(Us(new Dd()));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
