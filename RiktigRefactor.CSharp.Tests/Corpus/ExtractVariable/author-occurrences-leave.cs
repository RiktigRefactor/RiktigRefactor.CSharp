// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Lv(int x) {
 var a = /*[a*/x * 2/*]a*/;
 while (true) {
 if (a > 3) {
 x = 9;
 break;
 }
 if (a > 1) {
 x = 4;
 return x + "";
 }
 }
 return (x * 2) + "";
 }

    static void Main()
    {
        try
        {
            L(Lv(1)); L(Lv(2));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
