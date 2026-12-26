// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class PC2(int size) {
 public string Run() {
 var a = /*[a*/size + 1/*]a*/;
 size = 7;
 var b = size + 1;
 return a + " " + b;
 }
 }

    static void Main()
    {
        try
        {
            L(new PC2(1).Run());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
