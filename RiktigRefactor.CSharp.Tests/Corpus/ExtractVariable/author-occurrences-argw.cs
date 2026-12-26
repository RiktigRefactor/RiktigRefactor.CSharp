// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Aw(int x) {
 return F3(/*[a*/x + 1/*]a*/, x = 4, x + 1);
 }
 static string F3(int a, int b, int c) => a + " " + b + " " + c;

    static void Main()
    {
        try
        {
            L(Aw(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
