// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Bx(int x) {
 object a = /*[a*/(object)x/*]a*/;
 object b = (object)x;
 return ReferenceEquals(a, b) + "";
 }

    static void Main()
    {
        try
        {
            L(Bx(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
