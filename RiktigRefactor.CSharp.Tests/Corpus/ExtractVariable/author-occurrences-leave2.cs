// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Lv2(int x) {
 var a = /*[a*/x * 2/*]a*/;
 for (var i = 0; i < 3; i++) {
 if (i == 1) {
 x = 4;
 if (i == 1) continue;
 return "q";
 }
 a += x * 2;
 }
 return a + "";
 }

    static void Main()
    {
        try
        {
            L(Lv2(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
