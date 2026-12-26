// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string IP(in int x, ref int y) {
 var a = /*[a*/x + 1/*]a*/;
 y = 9;
 var b = x + 1;
 return a + " " + b;
 }

    static void Main()
    {
        try
        {
            var v2 = 1; L(IP(in v2, ref v2));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
