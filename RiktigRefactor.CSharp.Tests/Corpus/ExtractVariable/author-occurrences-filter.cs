// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Fi(int x) {
 var a = 0;
 try {
 a = /*[a*/x * 2/*]a*/;
 throw new Exception();
 }
 catch when ((x = 5) > 0) {
 a += x * 2;
 }
 return a + "";
 }

    static void Main()
    {
        try
        {
            L(Fi(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
