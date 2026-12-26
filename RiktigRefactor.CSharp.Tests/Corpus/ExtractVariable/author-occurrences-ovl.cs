// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string O(object o) => "object";
 static string O(int i) => "int";
 static string O(byte b) => "byte";
 static string Ov() {
 var a = O(/*[a*/5/*]a*/);
 byte b = 5;
 return a + O(5) + b;
 }

    static void Main()
    {
        try
        {
            L(Ov());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
