// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
struct ST2 {
 public int V;
 public string Run() {
 var a = /*[a*/V + 1/*]a*/;
 this = new ST2 {
 V = 8 }
;
 var b = V + 1;
 return a + " " + b;
 }
 }

    static void Main()
    {
        try
        {
            L(new ST2().Run());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
