// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Pv(object o) {
 if (o is int n) {
 var a = /*[a*/n + 1/*]a*/;
 if (o is int m && m > 0) n = m + 5;
 return a + " " + (n + 1);
 }
 return "";
 }

    static void Main()
    {
        try
        {
            L(Pv(3));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
