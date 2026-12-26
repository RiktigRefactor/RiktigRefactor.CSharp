// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
struct ST {
 public int V;
 public string Run() {
 var a = /*[a*/this.V + 1/*]a*/;
 this.V = 4;
 var b = this.V + 1;
 return a + " " + b;
 }
 }

    static void Main()
    {
        try
        {
            L(new ST().Run());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
