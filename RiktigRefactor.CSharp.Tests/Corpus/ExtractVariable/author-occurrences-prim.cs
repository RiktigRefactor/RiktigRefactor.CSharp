// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class PC(int size) {
 public string Run() {
 var a = /*[a*/size + 1/*]a*/;
 Grow();
 var b = size + 1;
 return a + " " + b;
 }
 void Grow() {
 size++;
 }
 }

    static void Main()
    {
        try
        {
            L(new PC(1).Run());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
