// ATTACK a -
// ATTACK b -
// ATTACK d -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Where([System.Runtime.CompilerServices.CallerFilePath] string? f = null, [System.Runtime.CompilerServices.CallerMemberName] string? m = null) => T(System.IO.Path.GetFileName(f) + " " + m);
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        /*@a*/if (c)
        {
            T("t");
            Where();
        }
        else
        {
            T("f");
            Where();
        }
#line 1 "other.cs"
        T("end");
#line default
#line 1 "pre.cs"
        /*@b*/if (c)
        {
            T("t");
            Where();
        }
        else
        {
            T("f");
            Where();
        }
#line default
        T("end");
        /*@d*/if (c)
        {
            T("t");
            Where();
        }
        else
        {
            T("f");
            Where();
        }
#line (200, 1) - (200, 30) "span.cs"
        T("end");
#line default
    }
}
