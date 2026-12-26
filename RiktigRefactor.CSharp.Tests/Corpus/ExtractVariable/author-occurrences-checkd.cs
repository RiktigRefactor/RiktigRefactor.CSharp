// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Ck(int x) {
 var a = unchecked(/*[a*/x * 2/*]a*/);
 try {
 a = checked(x * 2);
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
            L(Ck(int.MaxValue));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
