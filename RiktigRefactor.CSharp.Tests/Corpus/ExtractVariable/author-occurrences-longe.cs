// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Le(int x) {
 long k = /*[a*/x + 1/*]a*/;
 double d = x + 1;
 int? n = x + 1;
 return k + " " + d + " " + n;
 }

    static void Main()
    {
        try
        {
            L(Le(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
