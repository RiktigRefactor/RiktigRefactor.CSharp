// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Sw(int x) {
 var a = /*[a*/x + 1/*]a*/;
 return x switch {
 1 => x + 1, 2 when x + 1 == 3 => a, _ => 0 }
 + "";
 }

    static void Main()
    {
        try
        {
            L(Sw(1)); L(Sw(2));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
