// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
struct Q {
 public int V;
 public Q With(int v) {
 V = v;
 return this;
 }
 }
 class QH {
 public Q P {
 get;
 set;
 }
 }
 static string Rm(QH h) {
 var a = /*[a*/h.P/*]a*/.With(3).V;
 var b = h.P.V;
 return a + " " + b;
 }

    static void Main()
    {
        try
        {
            L(Rm(new QH()));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
