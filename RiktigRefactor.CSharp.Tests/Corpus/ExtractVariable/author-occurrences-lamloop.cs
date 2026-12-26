// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Ll() {
 var fs = new System.Collections.Generic.List<Func<int>>();
 for (var i = 0; i < 3; i++) {
 var j = i;
 var a = /*[a*/j * 2/*]a*/;
 fs.Add(() => j * 2);
 if (a > 9) return "x";
 }
 var r = "";
 foreach (var f in fs) r += f();
 return r;
 }

    static void Main()
    {
        try
        {
            L(Ll());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
