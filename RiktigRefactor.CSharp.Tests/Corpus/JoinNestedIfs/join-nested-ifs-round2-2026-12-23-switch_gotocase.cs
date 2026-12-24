// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;
using System.Linq;


partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static int t = 100;
    const int K = 1;

    static int cnt;
    static bool Next(out int v) { v = ++cnt; return true; }

    static void Main()
    {

        object o = 3; int n = 0; var fs = new List<Func<int>>();
        switch (n)
        {
            case 0:
                /*@a*/if (T("a"))
                {
                    if (Next(out var t))
                    {
                        fs.Add(() => t);
                    }
                }
                if (fs.Count < 3) goto case 0;
                break;
        }
        foreach (var f in fs) W(f());
        switch (n)
        {
            case 0:
                /*@b*/if (T("a"))
                {
                    if (Next(out var t))
                    {
                        W(t);
                    }
                }
                if (cnt < 6) goto case 0;
                break;
        }
        switch (n)
        {
            case 0:
                /*@c*/if (T("a"))
                {
                    if (Next(out var t))
                    {
                        unsafe { int* p = &t; *p += 1; W(*p); }
                    }
                }
                if (cnt < 9) goto case 0;
                break;
        }
        switch (n)
        {
            case 0:
                /*@d*/if (T("a"))
                {
                    if (Next(out var t))
                    {
                        ref int r = ref t; r++; W(r);
                    }
                }
                if (cnt < 12) goto case 0;
                break;
        }
        switch (n)
        {
            case 0:
                /*@e*/if (T("a"))
                {
                    if (Next(out var t) && fs.Count > 0)
                    {
                        var q = from z in new[] { 1 } select z + t;
                        fs.Add(() => q.First());
                    }
                }
                if (cnt < 15) goto case 0;
                break;
        }
        foreach (var f in fs) W(f());

    }
}
