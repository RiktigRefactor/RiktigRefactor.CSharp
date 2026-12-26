// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Cp(int x) {
 Action g = () => x = 8;
 var a = /*[a*/x + 1/*]a*/;
 g();
 return a + " " + (x + 1);
 }

    static void Main()
    {
        try
        {
            L(Cp(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
