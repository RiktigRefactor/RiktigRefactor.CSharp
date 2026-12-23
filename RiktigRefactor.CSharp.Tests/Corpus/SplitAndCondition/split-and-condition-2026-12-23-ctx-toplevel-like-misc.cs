// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
static class MI
{
    public static void Run(bool p, bool q, int m)
    {
        int y;
        /*@a*/if (H.T("a", p) && (y = m) > 1) Console.WriteLine(y);
        int z;
        /*@b*/if ((z = m) > 0 && z > 1) { z++; }
        Console.WriteLine(z);
        int guard = 0;
        while (guard++ < 3)
        {
            /*@c*/if (H.T("c", p) && H.T("d", q)) break;
            /*@d*/if (H.T("e", !p) && H.T("f", !q)) return;
            p = !p; q = !q;
        }
        Console.WriteLine("end");
        lock (typeof(MI)) { /*@e*/if (p && q) Console.WriteLine("l"); }
        try { /*@f*/if (p && q) throw new Exception("t"); } catch (Exception e) when (e.Message == "t" && p) { /*@g*/if (p && e.Message.Length == 1) Console.WriteLine("c"); } finally { /*@h*/if (p && q) Console.WriteLine("f"); }
        var arr = new[] { new[] { p, q } };
        /*@i*/if (arr[0][0] && arr[^1][^1] && arr is [[true, ..]]) Console.WriteLine("i");
        List<bool>? lst = p ? [q, .. arr[0]] : null;
        /*@j*/if (lst?[0] == true && lst!.Count == 3 && lst[1..] is [_, true]) Console.WriteLine("j");
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            MI.Run(p, q, m);
        }
    }
}
