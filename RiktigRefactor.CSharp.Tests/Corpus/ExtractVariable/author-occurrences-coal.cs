// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Cl(string? s) {
 var a = /*[a*/s ?? "n"/*]a*/;
 s ??= "m";
 return a + (s ?? "n");
 }

    static void Main()
    {
        try
        {
            L(Cl(null));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
