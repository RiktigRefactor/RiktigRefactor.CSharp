// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Re(string s) {
 var a = /*[a*/s + "b"/*]a*/;
 var b = s + "b";
 return ReferenceEquals(a, b) + "";
 }

    static void Main()
    {
        try
        {
            L(Re("x"));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
