// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;

    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return false; }
    static bool Pp() { Console.Write("p"); return true; }
    static void S(int k = 0) => Console.WriteLine("S" + k);
    static void T() => Console.WriteLine("T");
    static void Main()
    {
        /*@a*/if (A() && B()) S();
#if X1 && X2 && X3 && X4 && X5 && X6 && X7 && X8 && X9 && X10 && X11 && X12 && X13 && X14 && X15 && X16 && X17 && X18 && X19 && X20 && X21 && X22 && X23 && X24 && X25 && X26 && X27 && X28 && X29 && X30 && X31 && X32 && X33 && X34 && X35 && X36 && X37 && X38 && X39 && X40
        else T();
#endif
        Console.WriteLine(P.t);
    }
}
