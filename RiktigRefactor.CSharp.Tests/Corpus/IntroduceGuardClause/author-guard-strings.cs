// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static string F(bool a, bool b)
    {
        string s = "";
        /*@a*/if (a)
        {
            s = @"x
              y";
            s += $"""
                r
                  q
                """;
        }
        return s + @"
          z";
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
