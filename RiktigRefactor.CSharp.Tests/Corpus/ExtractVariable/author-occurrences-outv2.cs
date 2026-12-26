// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Ou2(int x) {
 var a = /*[a*/x + 1/*]a*/;
 Set2(ref x, 3, x + 1);
 return a + " " + x + " " + (x + 1);
 }
 static void Set2(ref int x, int k, int v) {
 x = v * k;
 }

    static void Main()
    {
        try
        {
            L(Ou2(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
