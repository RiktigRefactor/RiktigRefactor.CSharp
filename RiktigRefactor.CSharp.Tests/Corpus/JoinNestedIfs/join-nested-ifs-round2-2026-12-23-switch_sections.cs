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


partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static int t = 100;
    const int K = 1;

    static void Main()
    {

        object o = 3;
        for (int i = 0; i < 4; i++)
        {
            switch (i)
            {
                case 0:
                    /*@a*/if (T("a"))
                    {
                        if (o is int t)
                        {
                            W(t);
                        }
                    }
                    break;
                case 1:
                    t = 5;
                    break;
                default:
                    W(P.t);
                    break;
            }
            switch (i)
            {
                case 1:
                    t = 6;
                    break;
                case 0:
                    /*@b*/if (T("a"))
                        if (o is int t)
                            W(t);
                    break;
                default:
                    W(P.t);
                    break;
            }
            switch (i)
            {
                case 0:
                    /*@c*/if (T("a"))
                    {
                        if (o is int t)
                        {
                            W(t);
                        }
                    }
                    break;
                case 1:
                {
                    Action act = () => { @t = 7; };
                    act();
                    break;
                }
                default:
                    W(P.t);
                    break;
            }
            switch (i)
            {
                case 0:
                    /*@d*/if (T("a"))
                    {
                        if (o is int t)
                        {
                            W(t);
                        }
                    }
                    break;
                case int n when t > 5 && n == 1:
                    W("when");
                    break;
                default:
                    W(P.t);
                    break;
            }
            switch (i)
            {
                case 0:
                {
                    /*@e*/if (T("a"))
                    {
                        if (o is int t)
                        {
                            W(t);
                        }
                    }
                    break;
                }
                case 1:
                    t = 8;
                    break;
                default:
                    W(P.t);
                    break;
            }
            switch (t)
            {
                case 8:
                    /*@f*/if (T("a"))
                    {
                        if (o is int t)
                        {
                            W(t);
                        }
                    }
                    break;
                default:
                    W("other");
                    break;
            }
            switch (i)
            {
                case 0:
                    /*@g*/if (T("a"))
                    {
                        if (o is int K)
                        {
                            W(K);
                        }
                    }
                    break;
                case K:
                    W("K");
                    break;
            }
            switch (i)
            {
                case 0:
                    /*@h*/if (T("a"))
                    {
                        if (o is int t)
                        {
                            W(t);
                        }
                    }
                    break;
                case 1:
                    void LF() { t = 9; }
                    LF();
                    break;
                case 2:
                    W(P.t);
                    break;
            }
        }
        W(P.t);

    }
}
