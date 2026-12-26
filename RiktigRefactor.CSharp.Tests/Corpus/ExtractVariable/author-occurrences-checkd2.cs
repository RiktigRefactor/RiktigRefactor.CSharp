// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Ck2(int x) {
 var a = /*[a*/x * 2/*]a*/;
 try {
 checked {
 a = x * 2;
 }
 }
 catch (OverflowException) {
 return "over";
 }
 return a + "";
 }

    static void Main()
    {
        try
        {
            L(Ck2(int.MaxValue));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
