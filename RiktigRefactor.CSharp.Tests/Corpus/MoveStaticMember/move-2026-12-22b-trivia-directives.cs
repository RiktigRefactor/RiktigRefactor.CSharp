// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q --allow-caller-info-changes
using System;
using System.IO;
using System.Runtime.CompilerServices;
static class L { public static string Where([CallerFilePath] string f = "") => Path.GetFileName(f); }
class P
{
#line 100 "virtual.cs"
    public static string /*@a*/A() => "A";
    public static string After() => L.Where();
#line default
    public static string Mid() => L.Where();
#region R
    public static string /*@b*/B() => "B";
#endregion
#pragma warning disable CS0168
    public static string /*@c*/C() { int unused; return "C"; }
#pragma warning restore CS0168
#nullable disable
    public static string /*@d*/D(string s) => s;
#nullable restore
#line 200 "virtual2.cs"
    public static string /*@e*/E() => L.Where();
#line default
    public static string /*@f*/F() => "F";
#line hidden
    public static string After2() => L.Where();
#line default
#line 300 "v3.cs"
    public static string /*@g*/G() => "G";
    public static string After3() => L.Where();
#line default
}
class Prog { static void Main() { Console.WriteLine(P.A() + P.After() + P.Mid() + P.B() + P.C() + P.D("d") + P.E() + P.F() + P.After2() + P.G() + P.After3() + Q.Qw()); } }
//// FILE Q.cs
#line 500 "qv.cs"
class Q { 
  public static string Qw() => L.Where();
}
