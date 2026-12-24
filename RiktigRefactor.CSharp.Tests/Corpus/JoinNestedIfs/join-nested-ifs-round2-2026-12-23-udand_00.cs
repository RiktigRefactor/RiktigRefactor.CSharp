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
// ATTACK k -
using System;
using System.Collections.Generic;
using System.Linq;


struct S
{
    public bool V; public string N;
    public S(bool v, string n) { V = v; N = n; }
    public static S operator &(S a, S b) { Console.WriteLine("&" + a.N + b.N); return new S(a.V & b.V, a.N + b.N); }
    public static bool operator true(S a) { Console.WriteLine("true " + a.N); return a.V; }
    public static bool operator false(S a) { Console.WriteLine("false " + a.N); return !a.V; }
    public static implicit operator bool(S a) { Console.WriteLine("conv " + a.N); return a.V; }
}

partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static void Main()
    {

        var s1 = new S(false, "s1"); var s2 = new S(false, "s2"); bool x = true, a = true;
        /*@a*/if (a)
        {
            if (s1 && s2 && x)
            {
                W("body");
            }
        }
        /*@b*/if (T("a"))
            if (s1 && s2 && T("x") && T("y"))
                W("body2");
        /*@c*/if (s1 && s2 && x)
        {
            if (a)
            {
                W("body3");
            }
        }
        /*@d*/if (a)
        {
            if ((s1 && s2) && x)
            {
                W("body4");
            }
        }
        /*@e*/if (a)
        {
            if (x && s1 && s2)
            {
                W("body5");
            }
        }
        /*@f*/if (a)
        {
            if (s1 && x)
            {
                W("body6");
            }
        }
        /*@g*/if (x && s1)
        {
            if (s2 && x)
            {
                W("body7");
            }
        }
        /*@h*/if (a)
        {
            if (s1 & s2 && x)
            {
                W("body8");
            }
        }
        /*@i*/if (a)
        {
            if (s1)
            {
                W("body9");
            }
        }
        /*@j*/if (s1)
        {
            if (a)
            {
                W("body10");
            }
        }
        /*@k*/if (a)
        {
            if (s1 && s2)
            {
                W("body11");
            }
        }

    }
}
