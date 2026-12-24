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
// ATTACK l -
// ATTACK m -
using System;
using System.Collections.Generic;
using System.Linq;


class U
{
    public string N; public U(string n) { N = n; }
    public static bool operator &(U a, U b) { Console.WriteLine("&" + a.N + b.N); return true; }
    public static bool operator |(U a, U b) { Console.WriteLine("|" + a.N + b.N); return true; }
}
class C1
{
    public static implicit operator bool(C1 c) { Console.WriteLine("C1 conv"); return true; }
}
class TF
{
    public string N; public TF(string n) { N = n; }
    public static TF operator &(TF a, TF b) { Console.WriteLine("&" + a.N + b.N); return new TF(a.N + b.N); }
    public static bool operator true(TF a) { Console.WriteLine("true " + a.N); return true; }
    public static bool operator false(TF a) { Console.WriteLine("false " + a.N); return false; }
    public static implicit operator bool(TF a) { Console.WriteLine("conv " + a.N); return true; }
}

partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static void Main()
    {

        var u1 = new U("u1"); var u2 = new U("u2"); bool a = true; dynamic d = true; object o = true;
        /*@a*/if (a)
        {
            if (u1 & u2)
            {
                W("b1");
            }
        }
        /*@b*/if (u1 & u2)
        {
            if (u2 | u1)
            {
                W("b2");
            }
        }
        /*@c*/if (a)
        {
            if (d)
            {
                W("b3");
            }
        }
        /*@d*/if (a)
        {
            if ((bool)d && a)
            {
                W("b4");
            }
        }
        /*@e*/if (a)
        {
            if (a && d)
            {
                W("b5");
            }
        }
        /*@f*/if (a)
        {
            if (d && a && a)
            {
                W("b6");
            }
        }
        /*@g*/if (d is bool)
        {
            if (o is true)
            {
                W("b7");
            }
        }
        /*@h*/if (a)
        {
            if (d == true)
            {
                W("b8");
            }
        }
        /*@i*/if (a)
        {
            if (!d)
            {
                W("b9");
            }
        }
        /*@j*/if (a)
        {
            if (new C1() && a)
            {
                W("b10");
            }
        }
        /*@k*/if (a)
        {
            if (a && new C1())
            {
                W("b11");
            }
        }
        /*@l*/if (a)
        {
            if (new C1() && new C1() && a)
            {
                W("b12");
            }
        }
        /*@m*/if (a)
        {
            if (new TF("p") && new TF("q") && a)
            {
                W("b13");
            }
        }

    }
}
