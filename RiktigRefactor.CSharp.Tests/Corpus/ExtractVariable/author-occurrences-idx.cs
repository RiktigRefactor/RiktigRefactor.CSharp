// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class Ix {
 int v;
 public int this[int i] {
 get => ++v;
 }
 }
 static string Ix1(Ix x) {
 var a = /*[a*/x[0/*]a*/];
 return a + " " + x[0];
 }

    static void Main()
    {
        try
        {
            L(Ix1(new Ix()));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
