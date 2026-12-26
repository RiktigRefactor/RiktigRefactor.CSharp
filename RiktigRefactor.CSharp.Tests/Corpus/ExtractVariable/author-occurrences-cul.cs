// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
static string Cu(double d) {
 var k = /*[a*/d + ""/*]a*/;
 System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("de-DE");
 var z = d + "";
 System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
 return k + z;
 }

    static void Main()
    {
        try
        {
            L(Cu(1.5));
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
