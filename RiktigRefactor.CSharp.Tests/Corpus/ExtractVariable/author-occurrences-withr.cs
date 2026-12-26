// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
record Rc(int A);
 static string Wr(Rc r) {
 var k = /*[a*/r.A + 1/*]a*/;
 r = r with {
 A = 7 }
;
 return k + " " + (r.A + 1);
 }

    static void Main()
    {
        try
        {
            L(Wr(new Rc(1)));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
