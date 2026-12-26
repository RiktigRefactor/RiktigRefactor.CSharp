// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static string Helper(long v) => "long";
    static string F(bool c)
    {
        /*@a*/if (c)
        {
            string Helper(int v) => "int";
            L(Helper(2));
        }
        return Helper(1);
    }
    static string G(bool c)
    {
        while (true)
        {
            /*@b*/if (c)
            {
                string Helper(int v) => "int";
                L(Helper(2));
            }
            throw new Exception(Helper(1));
        }
    }
    static string H(bool c, object o)
    {
        /*@c*/if (c)
        {
            L("c");
        }
        return o switch { int v => "int " + v, string v => "str " + v, _ => "other" };
    }
    static string I(bool c, object o)
    {
        /*@d*/if (c)
        {
            var v = 5;
            L(v);
        }
        return o switch { int v => "int " + v, string v => "str " + v, _ => "other" };
    }
    static void Main() { L(F(true)); L(F(false)); try { G(true); } catch (Exception e) { L(e.Message); } try { G(false); } catch (Exception e) { L(e.Message); } L(H(true, 1)); L(H(false, "s")); L(I(true, 1)); L(I(false, "s")); }
}
