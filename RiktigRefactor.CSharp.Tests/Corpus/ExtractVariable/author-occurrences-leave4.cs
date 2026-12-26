// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Lv4(int x) {
 var a = /*[a*/x * 2/*]a*/;
 try {
 if (a > 0) {
 x = 4;
 return "r";
 }
 }
 finally {
 L(x * 2);
 }
 return "s";
 }

    static void Main()
    {
        try
        {
            L(Lv4(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
