// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Fn(int x) {
 var a = /*[a*/x * 2/*]a*/;
 try {
 return a + "";
 }
 finally {
 x = 4;
 L(x * 2);
 }
 }

    static void Main()
    {
        try
        {
            L(Fn(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
