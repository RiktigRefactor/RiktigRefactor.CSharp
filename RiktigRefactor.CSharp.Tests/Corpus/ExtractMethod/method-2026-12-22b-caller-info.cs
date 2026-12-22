// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK a2 Extracted --allow-caller-info-changes
// ATTACK e Extracted
// ATTACK f Extracted
using System;
using System.Runtime.CompilerServices;
class P
{
    int f = 1;
    static bool Check(bool b, [CallerArgumentExpression("b")] string s = "") { Console.WriteLine(s); return b; }
    static string Who([CallerMemberName] string s = "") => s;
    static int Line([CallerLineNumber] int l = 0) => 0;
    static string File([CallerFilePath] string s = "") => s.Length > 0 ? "file" : "";
    void M()
    {
        /*[a*/Check(f > 0);/*]a*/
        Check(/*[b*/f + 1/*]b*/ > 0);
        /*[a2*/Check(f > 0);/*]a2*/
        Check(/*[b2*/f + 1/*]b2*/ > 0);
        Console.WriteLine(/*[c*/Who()/*]c*/);
        /*[d*/Console.WriteLine(Line() + File());/*]d*/
        int x = 1;
        /*[e*/Check(x > 0);/*]e*/
        var p = this;
        /*[f*/Check(p.f > 0);/*]f*/
    }
    static void Main() { new P().M(); }
}
