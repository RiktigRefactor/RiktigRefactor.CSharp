// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Ou(int x) {
 var a = /*[a*/x + 1/*]a*/;
 Set(out x, x + 1);
 return a + " " + x;
 }
 static void Set(out int x, int v) {
 x = v * 10;
 }

    static void Main()
    {
        try
        {
            L(Ou(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
