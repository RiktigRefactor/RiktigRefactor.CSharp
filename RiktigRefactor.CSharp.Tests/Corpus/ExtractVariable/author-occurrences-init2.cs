// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class In2 {
 public int A;
 public In2 N = null!;
 }
 static string Ini2(In2 o) {
 var k = /*[a*/o.A + 1/*]a*/;
 o = new In2 {
 A = o.A + 1, N = o }
;
 return k + " " + (o.A + 1);
 }

    static void Main()
    {
        try
        {
            L(Ini2(new In2()));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
