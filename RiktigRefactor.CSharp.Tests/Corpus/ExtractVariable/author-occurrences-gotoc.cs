// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Gc(int x) {
 var k = /*[a*/x + 1/*]a*/;
 switch (k) {
 case 2: x = 5;
 goto case 3;
 case 3: k += x + 1;
 break;
 }
 return k + "";
 }

    static void Main()
    {
        try
        {
            L(Gc(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
