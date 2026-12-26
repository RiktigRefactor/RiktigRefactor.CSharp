// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static volatile int vv = 1;
 static string Vo() {
 var a = /*[a*/vv + 1/*]a*/;
 vv = 6;
 return a + " " + (vv + 1);
 }

    static void Main()
    {
        try
        {
            L(Vo());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
