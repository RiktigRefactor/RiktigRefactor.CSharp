// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Lv3(int x) {
 var a = /*[a*/x * 2/*]a*/;
 try {
 if (a > 0) {
 x = 4;
 throw new Exception();
 }
 }
 catch (Exception) {
 }
 return a + " " + (x * 2);
 }

    static void Main()
    {
        try
        {
            L(Lv3(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
