// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static string F(bool c)
    {
        /*@a*/if (c)
        {
            return "x";
        }
        else
        {
            var s = @"one
            two
        three";
            L(s);
            var t = """
                raw
                  text
                """;
            L(t);
        }
        return "y";
    }
    static string G(bool c)
    {
        /*@b*/if (c)
        {
            L("in");
        }
        return @"line1
        line2";
    }
    static string H(bool c, int v)
    {
        /*@c*/if (c)
        {
            var s = $@"a{
                v
                }b
            c";
            L(s);
        }
        else
        {
            return "no";
        }
        return "y";
    }
    static string I(bool c, int v)
    {
        /*@d*/if (c)
        {
            L("in");
        }
        return $"""
            v={v}
              done
            """;
    }
    static string J(bool c, int v)
    {
        /*@e*/if (c)
        {
            var s = "a" + @"
" + v;
            L(s); /* multi
            line */ L(v);
        }
        else
        {
            return "no";
        }
        return "y";
    }
    static void Main() { L(F(true)); L(F(false)); L(G(true)); L(G(false)); L(H(true, 1)); L(H(false, 1)); L(I(true, 1)); L(I(false, 1)); L(J(true, 1)); L(J(false, 1)); }
}
