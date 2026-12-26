// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class B1 {
 public virtual int V {
 get;
 set;
 }
 }
 class D1 : B1 {
 int k;
 public override int V {
 get => ++k;
 }
 }
 static string Vi(B1 b) {
 var a = /*[a*/b.V/*]a*/;
 return a + " " + b.V;
 }

    static void Main()
    {
        try
        {
            L(Vi(new D1()));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
