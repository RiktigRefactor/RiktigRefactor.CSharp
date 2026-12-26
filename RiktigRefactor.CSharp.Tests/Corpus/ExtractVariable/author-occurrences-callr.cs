// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Cr(string s, [System.Runtime.CompilerServices.CallerArgumentExpression("s")] string e = "") => e;
 static string Cr1(int x) {
 var k = /*[a*/x + "1"/*]a*/;
 return k + Cr(x + "1");
 }

    static void Main()
    {
        try
        {
            L(Cr1(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
