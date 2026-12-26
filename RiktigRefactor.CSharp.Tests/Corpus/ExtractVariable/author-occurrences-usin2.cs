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
 var k = (d.V + 1);
 using (d) {
 k++;
 }
 return k + " " + (d.V + 1);
 }
static string Us2(Dd d) {
 var k = /*[a*/d.V + 1/*]a*/;
 {
 using var e = d;
 k++;
 }
 return k + " " + (d.V + 1);
 }

    static void Main()
    {
        try
        {
            L(Us2(new Dd()));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
