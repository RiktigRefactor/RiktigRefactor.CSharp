// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Sp(int x) {
 var s = new Span<int>(ref x);
 var a = /*[a*/x + 1/*]a*/;
 s[0] = 6;
 return a + " " + (x + 1);
 }

    static void Main()
    {
        try
        {
            L(Sp(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
