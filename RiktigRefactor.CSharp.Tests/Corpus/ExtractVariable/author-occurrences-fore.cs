// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Fe(string s) {
 var k = /*[a*/s.Length/*]a*/;
 foreach (var c in s) {
 s = "q";
 k += s.Length;
 }
 return k + "";
 }

    static void Main()
    {
        try
        {
            L(Fe("abc"));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
