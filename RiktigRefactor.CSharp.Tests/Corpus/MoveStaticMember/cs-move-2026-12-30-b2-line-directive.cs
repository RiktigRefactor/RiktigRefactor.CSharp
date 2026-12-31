// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System; using System.IO; using System.Runtime.CompilerServices;
class P
{
    public static string W([CallerFilePath] string f = "") => Path.GetFileName(f);
    public static string /*@a*/F() => W();
#line 1 "fake.cs"
    public static string /*@b*/G() => W();
    public static string H() => W();
#line default
    public static int /*@c*/I() => 1;
    public static string J() => W();
    static void Main() { Console.WriteLine(F() + G() + H() + J() + I() + Q.Z()); }
}
class Q { 
#line 7 "q.cs"
  public static string Z() => P.W();
#line default
}
