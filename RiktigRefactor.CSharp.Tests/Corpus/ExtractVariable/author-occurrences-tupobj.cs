// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string To(int x) {
 var a = /*[a*/(x, new int[1])/*]a*/;
 var b = (x, new int[1]);
 return ReferenceEquals(a.Item2, b.Item2) + "";
 }

    static void Main()
    {
        try
        {
            L(To(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
