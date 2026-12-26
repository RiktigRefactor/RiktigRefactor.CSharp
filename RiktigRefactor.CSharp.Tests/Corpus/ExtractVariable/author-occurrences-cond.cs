// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Co(int x) {
 var a = /*[a*/x + 1/*]a*/;
 for (; x + 1 < 5; x++) {
 a++;
 }
 return a + " " + x;
 }

    static void Main()
    {
        try
        {
            L(Co(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
