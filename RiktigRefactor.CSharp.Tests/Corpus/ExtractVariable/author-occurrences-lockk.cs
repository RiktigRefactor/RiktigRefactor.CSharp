// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Lk(int x) {
 var k = /*[a*/x + 1/*]a*/;
 lock (typeof(P)) {
 x = 3;
 }
 return k + " " + (x + 1);
 }

    static void Main()
    {
        try
        {
            L(Lk(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
