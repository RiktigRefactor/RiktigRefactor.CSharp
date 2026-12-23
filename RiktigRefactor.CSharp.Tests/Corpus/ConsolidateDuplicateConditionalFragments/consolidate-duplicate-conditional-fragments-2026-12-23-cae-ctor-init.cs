// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    class B0 { public string V; public B0(int v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) { V = v + "|" + e + "|"; } }
    class Q : B0
    {
        public Q(bool c) : base(1 +
            2)
        {
            /*@a*/if (c)
            {
                V += "t";
                V += Mk(3 +
                    4);
            }
            else
            {
                V += "f";
                V += Mk(3 +
                    4);
            }
        }
        static string Mk(int v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) => v + "|" + e + "|";
    }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        T(new Q(c).V);
    }
}
