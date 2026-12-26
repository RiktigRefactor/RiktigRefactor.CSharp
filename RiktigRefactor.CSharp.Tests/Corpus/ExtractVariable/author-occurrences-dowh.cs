// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Dw(int x) {
 var a = /*[a*/x + 1/*]a*/;
 do {
 x++;
 a += 1;
 }
 while (x + 1 < 5);
 return a + " " + x;
 }

    static void Main()
    {
        try
        {
            L(Dw(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
