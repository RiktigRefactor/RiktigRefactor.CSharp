// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Ll2() {
 var fs = new System.Collections.Generic.List<Func<int>>();
 for (var i = 0; i < 3; i++) {
 var a = /*[a*/i * 2/*]a*/;
 fs.Add(() => i * 2);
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
            L(Ll2());
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
