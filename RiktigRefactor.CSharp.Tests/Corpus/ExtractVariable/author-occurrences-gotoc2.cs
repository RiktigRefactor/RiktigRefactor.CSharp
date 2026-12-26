// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Gc2(int x) {
 var k = /*[a*/x + 1/*]a*/;
 var t = 0;
 switch (k) {
 case 3: k += x + 1;
 break;
 case 2: if (t++ > 0) break;
 x = 5;
 goto case 3;
 }
 return k + "";
 }

    static void Main()
    {
        try
        {
            L(Gc2(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
