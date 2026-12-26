// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Ac(int[] a, int i) {
 var x = /*[a*/a[i/*]a*/];
 i++;
 var y = a[i];
 i--;
 return x + " " + y + a[i];
 }

    static void Main()
    {
        try
        {
            L(Ac(new[] { 4, 5 }, 0));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
