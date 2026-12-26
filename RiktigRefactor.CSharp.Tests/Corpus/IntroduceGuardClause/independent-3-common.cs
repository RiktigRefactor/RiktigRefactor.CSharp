// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static string? Name(object? o)
    {
        /*@a*/if (o == null)
        {
            return null;
        }
        else
        {
            var s = o.ToString();
            return s;
        }
    }
    static int Two(bool c)
    {
        /*@b*/if (c)
        {
            var r = 1;
            return r;
        }
        else
        {
            var r = 2;
            return r;
        }
    }
    static int Chain(int v)
    {
        /*@c*/if (v < 0) return -1;
        else if (v == 0) return 0;
        else return 1;
    }
    static void Each(int[] xs)
    {
        foreach (var x in xs)
        {
            /*@d*/if (x > 0)
            {
                L(x);
            }
            else
            {
                continue;
            }
            L("after " + x);
        }
    }
    static void Val(string? s)
    {
        /*@e*/if (s != null && s.Length > 0)
        {
            L(s.Length);
        }
        else
        {
            throw new ArgumentException(nameof(s));
        }
    }
    static int Try(string s)
    {
        /*@f*/if (int.TryParse(s, out var v))
        {
            L(v);
        }
        else
        {
            return -1;
        }
        return v * 2;
    }
    static int Disp(bool c)
    {
        /*@g*/if (c)
        {
            using var m = new System.IO.MemoryStream();
            L(m.Length);
        }
        return 0;
    }
    static int Tern(bool c) { /*@h*/if (c) { L("c"); } else { return 1; } return 2; }
    static void Main()
    {
        L(Name(null)); L(Name(3)); L(Two(true)); L(Two(false)); L(Chain(-1)); L(Chain(0)); L(Chain(1)); Each(new[] { 1, -1, 2 });
        Val("ab"); try { Val(""); } catch (Exception e) { L(e.Message); } L(Try("4")); L(Try("x")); L(Disp(true)); L(Tern(true)); L(Tern(false));
    }
}
