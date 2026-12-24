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
#if Y1
        S(1);
#endif
#if Y2
        S(2);
#endif
#if Y3
        S(3);
#endif
#if Y4
        S(4);
#endif
#if Y5
        S(5);
#endif
#if Y6
        S(6);
#endif
#if Y7
        S(7);
#endif
#if Y8
        S(8);
#endif
#if Y9
        S(9);
#endif
#if Y10
        S(10);
#endif
#if Y11
        S(11);
#endif
#if Y12
        S(12);
#endif
#if Y13
        S(13);
#endif
#if Y14
        S(14);
#endif
#if Y15
        S(15);
#endif
#if Y16
        S(16);
#endif
#if Y17
        S(17);
#endif
#if Y18
        S(18);
#endif
#if Y19
        S(19);
#endif
#if Y20
        S(20);
#endif
#if Y21
        S(21);
#endif
#if Y22
        S(22);
#endif
#if Y23
        S(23);
#endif
#if Y24
        S(24);
#endif
#if Y25
        S(25);
#endif
#if Y26
        S(26);
#endif
#if Y27
        S(27);
#endif
#if Y28
        S(28);
#endif
#if Y29
        S(29);
#endif
#if Y30
        S(30);
#endif
        Console.WriteLine(P.t);
    }
}
