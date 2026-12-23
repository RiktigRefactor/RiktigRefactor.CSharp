// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}

static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            var s = $"""
                x{((Func<int>)(() => {
                    /*@a*/if (H.T("a", p) && H.T("b", q)) return 1;
                    return 2;
                }))()}y
                """;
            Console.WriteLine(s);
            var v = $@"x{((Func<int>)(() => {
/*@b*/if (H.T("a", p) && H.T("b", q)) return 1;
                    return 2;
                }))()}y
  z";
            Console.WriteLine(v);
            var u = $"x{((Func<int>)(() => { /*@c*/if (H.T("a", p) && H.T("b", q)) return 1; return 2; }))()}y";
            Console.WriteLine(u);
        }
    }
}
