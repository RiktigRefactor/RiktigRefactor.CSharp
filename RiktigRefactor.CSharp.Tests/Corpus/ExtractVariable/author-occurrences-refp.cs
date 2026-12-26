// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string RP(ref int x, ref int y) {
 var a = /*[a*/x + 1/*]a*/;
 y = 9;
 var b = x + 1;
 return a + " " + b;
 }

    static void Main()
    {
        try
        {
            var v = 1; L(RP(ref v, ref v));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
