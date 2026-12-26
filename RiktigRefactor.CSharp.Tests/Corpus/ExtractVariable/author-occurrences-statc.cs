// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static class Late {
 public static int V = P.Side();
 }
 static int sf;
 static int Side() {
 sf = 9;
 return 1;
 }
 class SC {
 public int V;
 public string Run() {
 var a = /*[a*/V + 1/*]a*/;
 var z = Late.V;
 var b = V + 1;
 return a + " " + b + z;
 }
 }

    static void Main()
    {
        try
        {
            L(new SC().Run());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
