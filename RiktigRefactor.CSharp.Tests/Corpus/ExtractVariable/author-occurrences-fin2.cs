// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Fn2(int x) {
 var a = /*[a*/x * 2/*]a*/;
 try {
 if (a > 1) {
 x = 4;
 return a + "";
 }
 }
 finally {
 L(x * 2);
 }
 return "z";
 }

    static void Main()
    {
        try
        {
            L(Fn2(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
