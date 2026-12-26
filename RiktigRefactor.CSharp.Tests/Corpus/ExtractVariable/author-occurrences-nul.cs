// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class N {
 public string? Name;
 }
 static string Nu(N n) {
 if (/*[a*/n.Name/*]a*/ == null) {
 return "none";
 }
 return n.Name.Length + n.Name;
 }

    static void Main()
    {
        try
        {
            L(Nu(new N { Name = "abc" })); L(Nu(new N()));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
