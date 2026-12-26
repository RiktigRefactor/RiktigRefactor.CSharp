// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Tm(int x) {
 var a = /*[a*/(x, 1)/*]a*/;
 a.Item1 = 5;
 var b = (x, 1);
 return a + " " + b;
 }

    static void Main()
    {
        try
        {
            L(Tm(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
