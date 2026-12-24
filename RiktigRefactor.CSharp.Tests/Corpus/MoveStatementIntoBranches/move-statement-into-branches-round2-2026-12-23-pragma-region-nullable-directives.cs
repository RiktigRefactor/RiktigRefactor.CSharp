// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Runtime.CompilerServices;
class P
{
    static void T(object s) => Console.WriteLine(s);
    static string File([CallerFilePath] string f = "", [CallerLineNumber] int l = 0, [CallerMemberName] string m = "") => System.IO.Path.GetFileName(f) + ":" + m;
    static void Run(bool c)
    {
        string? s = c ? "x" : null;
#line 100 "first.cs"
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@a*/T(File());
#line 200 "second.cs"
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
#line 300 "third.cs"
        /*@b*/T(File());
        if (c)
        {
            T("t");
#line 400 "fourth.cs"
        }
        else
        {
            T("e");
        }
        /*@c*/T(File());
#line default
        #region r
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@d*/T(s?.Length);
        #endregion
#pragma warning disable CS8602
#nullable disable
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@e*/T(s is null ? 0 : s.Length);
#nullable restore
#pragma warning restore CS8602
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
#pragma warning disable CS0168
        /*@f*/T(File());
    }
    static void Main() { Run(true); Run(false); }
}
