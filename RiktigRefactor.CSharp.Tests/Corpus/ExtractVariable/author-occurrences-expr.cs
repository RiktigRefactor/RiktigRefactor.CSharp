// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Et(int x) {
 var a = /*[a*/x + 1/*]a*/;
 System.Linq.Expressions.Expression<Func<int>> e = () => x + 1;
 return a + e.Body.ToString().Length.ToString();
 }

    static void Main()
    {
        try
        {
            L(Et(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
