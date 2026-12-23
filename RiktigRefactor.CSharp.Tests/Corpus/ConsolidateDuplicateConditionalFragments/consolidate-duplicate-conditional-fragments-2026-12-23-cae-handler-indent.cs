// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Val(object? b, [System.Runtime.CompilerServices.CallerArgumentExpression("b")] string? e = null) => T(b + "|" + e + "|");
    static void Log(H h) => T(h.S);
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int a = 1, b = 2;
        /*@a*/if (c)
        {
            T("t");
            Log($"x{a +
                b}y");
        }
        else
        {
            T("f");
            Log($"x{a +
    b}y");
        }
        /*@b*/if (c)
        {
            T("t");
            Val($@"x{a
               }y");
        }
        else
        {
            T("f");
            Val($@"x{a
     }y");
        }
        /*@d*/if (c)
        {
            T("t");
            Val($"x{a
               }y");
        }
        else
        {
            T("f");
            Val($"x{a
     }y");
        }
        /*@e*/if (c)
        {
            T("t");
            Val($"""
                x{a
                           }y
                """);
        }
        else
        {
            T("f");
            Val($"""
                x{a
                    }y
                """);
        }
            /*@f*/if (c)
            {
                T("t");
                Val($"x{a +
                    b}y");
            }
            else
            {
                T("f");
                Val($"x{a +
                    b}y");
            }
            /*@g*/if (c)
            {
                T("t");
                Log($"x{a +
                    b}y");
            }
            else
            {
                T("f");
                Log($"x{a +
                    b}y");
            }
            /*@h*/if (c)
            {
                T("t");
                Val($"x{(a +
                    b).ToString() + @"
                 k"}y");
            }
            else
            {
                T("f");
                Val($"x{(a +
                    b).ToString() + @"
                 k"}y");
            }
    }
}

[System.Runtime.CompilerServices.InterpolatedStringHandler]
struct H {
    public string S;
    public H(int l, int f) { S = ""; }
    public void AppendLiteral(string s) { S += s; }
    public void AppendFormatted<T>(T v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) { S += v + "<" + e + ">"; }
}