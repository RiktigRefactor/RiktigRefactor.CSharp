// ATTACK a Q
// ATTACK b Q
// ATTACK c Q2
// ATTACK d Q3
using System;
using System.IO;
using System.Runtime.CompilerServices;
static class L { public static string Where([CallerFilePath] string f = "") => Path.GetFileName(f); }
class P
{
    public static string /*@a*/A() => "A";
    public static string /*@b*/B() => L.Where();
    public static string /*@c*/C() => L.Where();
    public static string /*@d*/D() => L.Where();
}
class Prog { static void Main() { Console.WriteLine(P.A() + P.B() + P.C() + P.D() + Q.Qw() + Q2.Qw() + Q3.Qw()); } }
//// FILE Q.cs
class Q {
#line 500 "Program.cs"
  public static string Qw() => L.Where();
#line default
}
//// FILE Q2.cs
#line 1 "Program.cs"
class Q2 {
  public static string Qw() => L.Where();
}
//// FILE Q3.cs
class Q3 {
  public static string Qw() => L.Where();
#line 1 "Program.cs"
}
