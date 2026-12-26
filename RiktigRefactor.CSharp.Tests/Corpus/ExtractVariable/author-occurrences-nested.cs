// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Ne(int x) {
 var k = 0;
 if (x > 0) {
 k = /*[a*/x + 1/*]a*/;
 }
 while (k < 5) {
 k += x + 1;
 }
 return k + "";
 }

    static void Main()
    {
        try
        {
            L(Ne(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
