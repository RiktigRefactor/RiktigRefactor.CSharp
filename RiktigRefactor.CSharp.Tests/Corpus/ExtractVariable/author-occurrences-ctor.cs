// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class Ct {
 readonly int r;
 public string S;
 public Ct() {
 var a = /*[a*/r + 1/*]a*/;
 r = 3;
 var b = r + 1;
 S = a + " " + b;
 }
 }

    static void Main()
    {
        try
        {
            L(new Ct().S);
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
