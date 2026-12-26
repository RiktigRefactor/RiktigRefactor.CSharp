// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Dy(dynamic d) {
 var a = /*[a*/d + 1/*]a*/;
 d = 4;
 return a + " " + (d + 1);
 }

    static void Main()
    {
        try
        {
            L(Dy(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
