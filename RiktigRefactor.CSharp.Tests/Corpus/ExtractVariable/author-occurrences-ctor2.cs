// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class Ct2 {
 public int R {
 get;
 }
 public string S;
 public Ct2() {
 var a = /*[a*/R + 1/*]a*/;
 R = 3;
 var b = R + 1;
 S = a + " " + b;
 }
 }

    static void Main()
    {
        try
        {
            L(new Ct2().S);
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
