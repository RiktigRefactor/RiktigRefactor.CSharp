// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static unsafe string Pt1(int x) {
 int* p = &x;
 var a = /*[a*/x + 1/*]a*/;
 *p = 6;
 return a + " " + (x + 1);
 }

    static void Main()
    {
        try
        {
            L(Pt1(1));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
