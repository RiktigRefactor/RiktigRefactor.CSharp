// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class In1 {
 public int A;
 public int B;
 }
 static string Ini(int x) {
 var o = new In1 {
 A = /*[a*/x + 1/*]a*/, B = x + 1 }
;
 return o.A + " " + o.B;
 }

    static void Main()
    {
        try
        {
            L(Ini(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
