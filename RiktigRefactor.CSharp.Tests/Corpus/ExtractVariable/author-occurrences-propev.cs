// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class Ev {
 public event Action? E;
 public int V {
 get;
 set;
 }
 public string Run() {
 E += () => V = 9;
 var a = /*[a*/V + 1/*]a*/;
 E?.Invoke();
 var b = V + 1;
 return a + " " + b;
 }
 }

    static void Main()
    {
        try
        {
            L(new Ev().Run());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
